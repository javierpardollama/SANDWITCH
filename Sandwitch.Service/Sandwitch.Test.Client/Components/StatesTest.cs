using NUnit.Framework;
using Sandwitch.Test.Client.Pages;

namespace Sandwitch.Test.Client.Components;

[TestFixture]
public class StatesTest : BaseTest
{
    private StatesPage StatesPage;

    [SetUp]
    public new void SetUp()
    {
        StatesPage = new StatesPage(Driver, Wait);
    }

    [Test]
    public void Add()
    {
        StatesPage.NavigateToStates().ClickAddButton();

        Assert.That(StatesPage.IsAddModalDisplayed(), Is.True);

        StatesPage.PressEscape();

        Assert.Pass();
    }

    [Test]
    public void Edit()
    {
        StatesPage.NavigateToStates().ClickFirstTableCell();

        Assert.That(StatesPage.IsUpdateModalDisplayed(), Is.True);

        StatesPage.PressEscape();

        Assert.Pass();
    }
}