using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Sandwitch.Test.Client.Pages;

public class WindsPage(IWebDriver driver, WebDriverWait wait)
{
    private readonly By NavToggle = By.Id("nav-toggle");
    private readonly By NavWinds = By.Id("nav-winds");
    private readonly By AddButton = By.ClassName("add-button");
    private readonly By WindAddModal = By.Id("wind-add-modal");
    private readonly By WindUpdateModal = By.Id("wind-update-modal");
    private readonly By TableCells = By.TagName("td");

    public WindsPage NavigateToWinds()
    {
        wait.Until(d => d.FindElement(NavToggle)).Click();
        wait.Until(d => d.FindElement(NavWinds)).Click();
        return this;
    }

    public WindsPage ClickAddButton()
    {
        wait.Until(d => d.FindElement(AddButton)).Click();
        return this;
    }

    public bool IsAddModalDisplayed() => 
        wait.Until(d => d.FindElement(WindAddModal)).Displayed;

    public WindsPage ClickFirstTableCell()
    {
        var @firstcell = wait.Until(d => d.FindElements(TableCells)).First();
        @firstcell.Click();
        return this;
    }

    public bool IsUpdateModalDisplayed() => 
        wait.Until(d => d.FindElement(WindUpdateModal)).Displayed;

    public WindsPage PressEscape()
    {
        new Actions(driver).KeyDown(Keys.Escape).Perform();
        return this;
    }
}