using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Sandwitch.Test.Client.Pages;

public class FlagsPage(IWebDriver driver, WebDriverWait wait)
{
    private readonly By NavToggle = By.Id("nav-toggle");
    private readonly By NavFlags = By.Id("nav-flags");
    private readonly By AddButton = By.ClassName("add-button");
    private readonly By FlagAddModal = By.Id("flag-add-modal");
    private readonly By FlagUpdateModal = By.Id("flag-update-modal");
    private readonly By TableCells = By.TagName("td");

    public FlagsPage NavigateToFlags()
    {
        wait.Until(d => d.FindElement(NavToggle)).Click();
        wait.Until(d => d.FindElement(NavFlags)).Click();
        return this;
    }

    public FlagsPage ClickAddButton()
    {
        wait.Until(d => d.FindElement(AddButton)).Click();
        return this;
    }

    public bool IsAddModalDisplayed() => 
        wait.Until(d => d.FindElement(FlagAddModal)).Displayed;

    public FlagsPage ClickFirstTableCell()
    {
        var @firstcell = wait.Until(d => d.FindElements(TableCells)).First();
        @firstcell.Click();
        return this;
    }

    public bool IsUpdateModalDisplayed() => 
        wait.Until(d => d.FindElement(FlagUpdateModal)).Displayed;

    public FlagsPage PressEscape()
    {
        new Actions(driver).KeyDown(Keys.Escape).Perform();
        return this;
    }
}