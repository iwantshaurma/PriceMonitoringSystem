
using HtmlAgilityPack;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PriceMonitoringSystem.Services;

public static class PriceParser
{
    public static decimal? ExtractPrice(string html)
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);

        // 1. Поиск цены в структурированных данных JSON-LD.
        var scripts = document.DocumentNode.SelectNodes(
            "//script[@type='application/ld+json']"
        );

        if (scripts != null)
        {
            foreach (var script in scripts)
            {
                try
                {
                    using var json = JsonDocument.Parse(
                        script.InnerText
                    );

                    var price = FindOffersPrice(json.RootElement);

                    if (price.HasValue && price.Value > 0)
                        return price;
                }
                catch (JsonException)
                {
                    // Некорректный JSON пропускается.
                }
            }
        }

        // 2. Поиск цены в метатегах.
        var metaNodes = document.DocumentNode.SelectNodes(
            "//meta[@content]"
        );

        if (metaNodes != null)
        {
            foreach (var node in metaNodes)
            {
                string key =
                    node.GetAttributeValue("itemprop", "") + " " +
                    node.GetAttributeValue("property", "") + " " +
                    node.GetAttributeValue("name", "");

                if (key.Contains("price",
                    StringComparison.OrdinalIgnoreCase))
                {
                    string value =
                        node.GetAttributeValue("content", "");

                    var price = ParseNumber(value);

                    if (price.HasValue && price.Value > 0)
                        return price;
                }
            }
        }

        // 3. Поиск элементов с itemprop=price.
        var priceNodes = document.DocumentNode.SelectNodes(
            "//*[@itemprop='price']"
        );

        if (priceNodes != null)
        {
            foreach (var node in priceNodes)
            {
                string value = node.GetAttributeValue(
                    "content",
                    node.InnerText
                );

                var price = ParseNumber(value);

                if (price.HasValue && price.Value > 0)
                    return price;
            }
        }

        // 4. Поиск в атрибутах data-price.
        var dataPriceNodes = document.DocumentNode.SelectNodes(
            "//*[@data-price]"
        );

        if (dataPriceNodes != null)
        {
            foreach (var node in dataPriceNodes)
            {
                var price = ParseNumber(
                    node.GetAttributeValue("data-price", "")
                );

                if (price.HasValue && price.Value > 0)
                    return price;
            }
        }

        return null;
    }

    private static decimal? FindOffersPrice(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var result = FindOffersPrice(item);
                if (result.HasValue)
                    return result;
            }
        }

        if (element.ValueKind != JsonValueKind.Object)
            return null;

        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(
                "offers",
                StringComparison.OrdinalIgnoreCase))
            {
                var result = FindPriceInsideOffers(property.Value);

                if (result.HasValue)
                    return result;
            }

            if (property.Name.Equals(
                "@graph",
                StringComparison.OrdinalIgnoreCase))
            {
                var result = FindOffersPrice(property.Value);

                if (result.HasValue)
                    return result;
            }
        }

        return null;
    }

    private static decimal? FindPriceInsideOffers(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var result = FindPriceInsideOffers(item);
                if (result.HasValue)
                    return result;
            }
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            if (element.ValueKind == JsonValueKind.String)
                return null;

            return null;
        }

        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(
                "price",
                StringComparison.OrdinalIgnoreCase))
            {
                var price = ParseNumber(
                    property.Value.ToString()
                );

                if (price.HasValue && price.Value > 0)
                    return price;
            }

            if (property.Name.Equals(
                "offers",
                StringComparison.OrdinalIgnoreCase))
            {
                var result = FindPriceInsideOffers(property.Value);

                if (result.HasValue)
                    return result;
            }
        }

        return null;
    }

    private static decimal? ParseNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Replace('\u00A0', ' ');

        var match = Regex.Match(
            value,
            @"\d[\d\s]*(?:[,.]\d{1,2})?"
        );

        if (!match.Success)
            return null;

        string normalized = Regex.Replace(
            match.Value,
            @"\s",
            ""
        ).Replace(',', '.');

        if (decimal.TryParse(
            normalized,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal result))
        {
            return result > 0 ? result : null;
        }

        return null;
    }
}
