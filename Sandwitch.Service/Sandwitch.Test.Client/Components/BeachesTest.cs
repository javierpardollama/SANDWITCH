using NUnit.Framework;
using Sandwitch.Test.Client.Pages;

namespace Sandwitch.Test.Client.Components;

[TestFixture]
public class BeachesTest : BaseTest
{
    private BeachesPage BeachesPage;

    [SetUp]
    public new void SetUp()
    {
        BeachesPage = new BeachesPage(Driver, Wait);
    }

    [Test]
    public void Add()
    {
        BeachesPage.NavigateToBeaches().ClickAddButton();

        Assert.That(BeachesPage.IsAddModalDisplayed(), Is.True);

        BeachesPage.PressEscape();

        Assert.Pass();
    }

    [Test]
    public void Edit()
    {
        BeachesPage.NavigateToBeaches().ClickFirstTableCell();

        Assert.That(BeachesPage.IsUpdateModalDisplayed(), Is.True);

        BeachesPage.PressEscape();

        Assert.Pass();
    }
}