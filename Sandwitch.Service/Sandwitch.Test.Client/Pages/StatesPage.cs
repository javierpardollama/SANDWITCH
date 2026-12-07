using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Sandwitch.Test.Client.Pages;

public class StatesPage(IWebDriver driver, WebDriverWait wait)
{
    private readonly By NavToggle = By.Id("nav-toggle");
    private readonly By NavStates = By.Id("nav-states");
    private readonly By AddButton = By.ClassName("add-button");
    private readonly By StateAddModal = By.Id("state-add-modal");
    private readonly By StateUpdateModal = By.Id("state-update-modal");
    private readonly By TableCells = By.TagName("td");

    public StatesPage NavigateToStates()
    {
        wait.Until(d => d.FindElement(NavToggle)).Click();
        wait.Until(d => d.FindElement(NavStates)).Click();
        return this;
    }

    public StatesPage ClickAddButton()
    {
        wait.Until(d => d.FindElement(AddButton)).Click();
        return this;
    }

    public bool IsAddModalDisplayed() => 
        wait.Until(d => d.FindElement(StateAddModal)).Displayed;

    public StatesPage ClickFirstTableCell()
    {
        var @firstcell = wait.Until(d => d.FindElements(TableCells)).First();
        @firstcell.Click();
        return this;
    }

    public bool IsUpdateModalDisplayed() => 
        wait.Until(d => d.FindElement(StateUpdateModal)).Displayed;

    public StatesPage PressEscape()
    {
        new Actions(driver).KeyDown(Keys.Escape).Perform();
        return this;
    }
}