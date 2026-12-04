using NUnit.Framework;
using Sandwitch.Test.Client.Pages;

namespace Sandwitch.Test.Client.Components;

[TestFixture]
public class WindsTest : BaseTest
{
    private WindsPage WindsPage;

    [SetUp]
    public new void SetUp()
    {
        WindsPage = new WindsPage(Driver, Wait);
    }

    [Test]
    public void Add()
    {
        WindsPage.NavigateToWinds().ClickAddButton();

        Assert.That(WindsPage.IsAddModalDisplayed(), Is.True);

        WindsPage.PressEscape();

        Assert.Pass();
    }

    [Test]
    public void Edit()
    {
        WindsPage.NavigateToWinds().ClickFirstTableCell();

        Assert.That(WindsPage.IsUpdateModalDisplayed(), Is.True);

        WindsPage.PressEscape();

        Assert.Pass();
    }
}