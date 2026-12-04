using NUnit.Framework;
using Sandwitch.Test.Client.Pages;

namespace Sandwitch.Test.Client.Components;

[TestFixture]
public class FlagsTest : BaseTest
{
    private FlagsPage FlagsPage;

    [SetUp]
    public new void SetUp()
    {
        FlagsPage = new FlagsPage(Driver, Wait);
    }

    [Test]
    public void Add()
    {
        FlagsPage.NavigateToFlags().ClickAddButton();

        Assert.That(FlagsPage.IsAddModalDisplayed(), Is.True);

        FlagsPage.PressEscape();

        Assert.Pass();
    }

    [Test]
    public void Edit()
    {
        FlagsPage.NavigateToFlags().ClickFirstTableCell();

        Assert.That(FlagsPage.IsUpdateModalDisplayed(), Is.True);

        FlagsPage.PressEscape();

        Assert.Pass();
    }
}