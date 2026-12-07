using Microsoft.EntityFrameworkCore;
using Sandwitch.Domain.Dtos;
using Sandwitch.Domain.Entities;
using Sandwitch.Domain.Managers;
using Sandwitch.Domain.Profiles;
using Sandwitch.Infrastructure.Contexts.Interfaces;
using System.Linq.Expressions;

namespace Sandwitch.Infrastructure.Managers;

/// <summary>
///     Represents a <see cref="FinderManager" /> class. Inherits <see cref="BaseManager" />. Implements
///     <see cref="IFinderManager" />
/// </summary>
/// <param name="context">Injected <see cref="IApplicationContext" /></param>
public class FinderManager(
    IApplicationContext context) : BaseManager(context), IFinderManager
{
    /// <summary>
    ///     Finds All Finder
    /// </summary>
    /// <returns>Instance of <see cref="Task{IList{FinderDto}}" /></returns>
    public async Task<IList<FinderDto>> FindAllFinder()
    {
        var @statestask = new ValueTask<List<FinderDto>>(
            Context.State
                .AsNoTracking()
                .Select(p => p.ToFinder())
                .ToListAsync());

        var @townstask = new ValueTask<List<FinderDto>>(
            Context.Town
                .AsNoTracking()
                .Select(p => p.ToFinder())
                .ToListAsync());

        var @resultstasks = await Task.WhenAll(@statestask.AsTask(), @townstask.AsTask());

        var @finders = resultstasks[0].Union(resultstasks[1]).ToList();

        return @finders;
    }

    /// <summary>
    ///     Finds All Beach By Finder Id
    /// </summary>
    /// <param name="id">Injected <see cref="int" /></param>
    /// <param name="group">Injected <see cref="string" /></param>
    /// <returns>Instance of <see cref="Task{IList{BeachDto}}" /></returns>
    public async Task<IList<BeachDto>> FindAllBeachByFinderId(int @id, string @group)
    {
        Expression<Func<Beach, bool>> expression = group switch
        {
            nameof(Town) => x => x.BeachTowns.Any(y=> y.TownId == @id),
            nameof(State) => x => x.BeachTowns.Any(y => y.Town.StateId == @id),
            _ => x => false
        };

        IList<BeachDto> @beaches = await Context.Beach
            .TagWith("FindAllBeachByFinderId")
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x=> x.BeachTowns)
            .ThenInclude(x => x.Town)
            .Include(x => x.Historics)
            .ThenInclude(x => x.Wind)
            .Include(x => x.Historics)           
            .ThenInclude(x => x.Flag)
            .Where(expression)
            .Select(x =>x.ToDto())
            .ToListAsync();      

        return @beaches;
    }
}