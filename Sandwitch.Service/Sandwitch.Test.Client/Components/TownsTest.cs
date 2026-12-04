using NUnit.Framework;
using Sandwitch.Test.Client.Pages;

namespace Sandwitch.Test.Client.Components;

[TestFixture]
public class TownsTest : BaseTest
{
    private TownsPage TownsPage;

    [SetUp]
    public new void SetUp()
    {
        TownsPage = new TownsPage(Driver, Wait);
    }

    [Test]
    public void Add()
    {
        TownsPage.NavigateToTowns().ClickAddButton();

        Assert.That(TownsPage.IsAddModalDisplayed(), Is.True);

        TownsPage.PressEscape();

        Assert.Pass();
    }

    [Test]
    public void Edit()
    {
        TownsPage.NavigateToTowns().ClickFirstTableCell();

        Assert.That(TownsPage.IsUpdateModalDisplayed(), Is.True);

        TownsPage.PressEscape();

        Assert.Pass();
    }
}