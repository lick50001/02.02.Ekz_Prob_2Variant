using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Globalization;

namespace Parser
{
    public class Program
    {
        static void Main()
        {
            CultureInfo ru = new CultureInfo("ru-RU");
            Trace.Listeners.Add(new TextWriterTraceListener("log.txt"));
            Trace.AutoFlush = true;

            Console.WriteLine("Введите период обновления (в секундах)");
            int second = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите день и месяц за которые получить новость (dd:MM)");
            DateTime Date = DateTime.ParseExact(Console.ReadLine(), "dd:MM", null);

            HttpClient client = new HttpClient();

            while (true)
            {
                HttpResponseMessage response = client.GetAsync("https://www.fa.ru/perm/news/").Result;
                string html = response.Content.ReadAsStringAsync().Result;

                Trace.WriteLine("Status" + response.StatusCode);
                Trace.WriteLine("Content" + html);

                HtmlDocument doc = new HtmlDocument();
                doc.LoadHtml(html);

                var cards = doc.DocumentNode.SelectNodes("//article[contains(@class, 'news-card')]");
                List<NewsItem> newList = new List<NewsItem>();
                foreach (var card in cards)
                {
                    var titleNode = card.SelectSingleNode(".//*[contains(@class, 'news-card__title')]");
                    var dateNode = card.SelectSingleNode(".//*[contains(@class, 'news-card__date')]");
                    var linkNode = card.SelectSingleNode(".//a[contains(@class, 'news-card__link')]");

                    if (titleNode == null || dateNode == null || linkNode == null)
                        continue;

                    string title = titleNode.InnerText.Trim();
                    string datetext = dateNode.InnerText.Trim();
                    string link = "https://www.fa.ru/perm/" + linkNode.GetAttributeValue("href", "");
                    DateTime newsDate = DateTime.Parse(datetext, ru);

                    if (Date.Day != newsDate.Day || Date.Month != newsDate.Month)
                        continue;

                    newList.Add(new NewsItem(title, newsDate, link));

                    Console.WriteLine($"{newsDate:dd:MM} | {title} | {link}");
                }

                Thread.Sleep(second * 1000);
            }
        }
    }
}