using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Sandwitch.Test.Client.Pages;

public class BeachesPage(IWebDriver driver, WebDriverWait wait)
{
    private readonly By NavToggle = By.Id("nav-toggle");
    private readonly By NavBeaches = By.Id("nav-beaches");
    private readonly By AddButton = By.ClassName("add-button");
    private readonly By BeachAddModal = By.Id("beach-add-modal");
    private readonly By BeachUpdateModal = By.Id("beach-update-modal");
    private readonly By TableCells = By.TagName("td");

    public BeachesPage NavigateToBeaches()
    {
        wait.Until(d => d.FindElement(NavToggle)).Click();
        wait.Until(d => d.FindElement(NavBeaches)).Click();
        return this;
    }

    public BeachesPage ClickAddButton()
    {
        wait.Until(d => d.FindElement(AddButton)).Click();
        return this;
    }

    public bool IsAddModalDisplayed() => 
        wait.Until(d => d.FindElement(BeachAddModal)).Displayed;

    public BeachesPage ClickFirstTableCell()
    {
        var @firstcell = wait.Until(d => d.FindElements(TableCells)).First();
        @firstcell.Click();
        return this;
    }

    public bool IsUpdateModalDisplayed() => 
        wait.Until(d => d.FindElement(BeachUpdateModal)).Displayed;

    public BeachesPage PressEscape()
    {
        new Actions(driver).KeyDown(Keys.Escape).Perform();
        return this;
    }
}