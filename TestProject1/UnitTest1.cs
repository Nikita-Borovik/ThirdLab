using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TestProject1
{
    public class Tests
    {
        [Test]
        public void Test1()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://en.ehuniversity.lt/");

            IWebElement toggleMenu = driver.FindElement(By.CssSelector("div[id='toggle-menu']"));
            toggleMenu.Click();

            IWebElement aboutButton = driver.FindElement(By.CssSelector("li[id='menu-item-16178']"));
            aboutButton.Click();

            IWebElement title = driver.FindElement(By.XPath("//title"));

            Assert.Multiple(() =>
            {
                Assert.That(driver.Url, Is.EqualTo("https://en.ehuniversity.lt/about/"));
                Assert.That(driver.Title, Is.EqualTo("About"));
            });

            driver.Quit();
        }
        
        [Test]
        public void Test2()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://en.ehuniversity.lt/");

            IWebElement headerSearch = driver.FindElement(By.CssSelector("div[class='header-search']"));
            headerSearch.Click();

            IWebElement searchField = driver.FindElement(By.CssSelector("input[class='form-control']"));
            searchField.SendKeys("study programs");

            IWebElement submitButton = driver.FindElement(By.CssSelector("button[type=submit]"));
            submitButton.Click();

            Assert.That(driver.Url, Does.Contain("/?s=study+programs"));

            driver.Quit();
        }
            
        [Test]
        public void Test3()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://en.ehuniversity.lt/");

            IWebElement langSwitcher = driver.FindElement(By.CssSelector("li[onclick]"));
            langSwitcher.Click();

            IWebElement ltLangButton = driver.FindElement(By.CssSelector("li[plerdy-tracking-id='39047282601']"));
            ltLangButton.Click();

            Assert.That(driver.Url, Is.EqualTo("https://lt.ehuniversity.lt/"));
            
            driver.Quit();
        }

        [Test]
        public void Test4()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://en.ehu.lt/contact/");

            IWebElement eMail = driver.FindElement(By.CssSelector("li[plerdy-tracking-id='35448735101']"));

            IWebElement phoneLT = driver.FindElement(By.CssSelector("li[plerdy-tracking-id='50296369501']"));

            IWebElement phoneBY = driver.FindElement(By.CssSelector("li[plerdy-tracking-id='39744896801']"));

            IWebElement socialNet = driver.FindElement(By.CssSelector("li[plerdy-tracking-id='64965466401']"));


            Assert.That(eMail.Text, Is.EqualTo("E-mail: franciskscarynacr@gmail.com"));
            Assert.That(phoneLT.Text, Is.EqualTo("Phone (LT): +370 68 771365"));
            Assert.That(phoneBY.Text, Is.EqualTo("Phone (BY): +375 29 5781488"));
            Assert.That(socialNet.Text, Is.EqualTo("Join us in the social networks: Facebook Telegram VK"));

            driver.Quit();
        }
    }
}
