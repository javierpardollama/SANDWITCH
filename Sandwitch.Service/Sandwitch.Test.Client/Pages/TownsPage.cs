using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Sandwitch.Test.Client.Pages;

public class TownsPage(IWebDriver driver, WebDriverWait wait)
{
    private readonly By NavToggle = By.Id("nav-toggle");
    private readonly By NavTowns = By.Id("nav-towns");
    private readonly By AddButton = By.ClassName("add-button");
    private readonly By TownAddModal = By.Id("town-add-modal");
    private readonly By TownUpdateModal = By.Id("town-update-modal");
    private readonly By TableCells = By.TagName("td");

    public TownsPage NavigateToTowns()
    {
        wait.Until(d => d.FindElement(NavToggle)).Click();
        wait.Until(d => d.FindElement(NavTowns)).Click();
        return this;
    }

    public TownsPage ClickAddButton()
    {
        wait.Until(d => d.FindElement(AddButton)).Click();
        return this;
    }

    public bool IsAddModalDisplayed() => 
        wait.Until(d => d.FindElement(TownAddModal)).Displayed;

    public TownsPage ClickFirstTableCell()
    {
        var @firstcell = wait.Until(d => d.FindElements(TableCells)).First();
        @firstcell.Click();
        return this;
    }

    public bool IsUpdateModalDisplayed() => 
        wait.Until(d => d.FindElement(TownUpdateModal)).Displayed;

    public TownsPage PressEscape()
    {
        new Actions(driver).KeyDown(Keys.Escape).Perform();
        return this;
    }
}