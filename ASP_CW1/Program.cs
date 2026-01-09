var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const decimal UsdToRubRate = 78.23m;
const decimal RubToUsdRate = 1 / UsdToRubRate;

var converters = new Dictionary<string, string>
{
    ["USD в RUB"] = "/convert_DR?money=",
    ["RUB в USD"] = "/convert_RD?money=",
    ["°C в °F"] = "/convert_CF?degree=",
    ["°F в °C"] = "/convert_FC?degree=",
    ["Радианы в градусы"] = "/convert_RADtoDEG?radians=",
    ["Градусы в радианы"] = "/convert_DEGtoRAD?degrees="
};

app.MapGet("/", () => "УНИВЕРСАЛЬНЫЙ КОНВЕРТЕР\n\n" + string.Join("\n", converters.Select(c => $"{c.Key}: {c.Value}")));

// Маршруты
app.MapGet("/convert_DR", (string money) =>
    ConvertValue(money, m => $"{m}$ => {Math.Round(m * UsdToRubRate, 2)}₽"));

app.MapGet("/convert_RD", (string money) =>
    ConvertValue(money, m => $"{m}₽ => {Math.Round(m * RubToUsdRate, 2)}$"));

app.MapGet("/convert_CF", (string degree) =>
    ConvertValue(degree, d => $"{d}°C => {(9.0 / 5.0 * (double)d + 32):F2}°F"));

app.MapGet("/convert_FC", (string degree) =>
    ConvertValue(degree, d => $"{d}°F => {(5.0 / 9.0 * ((double)d - 32)):F2}°C"));

app.MapGet("/convert_RADtoDEG", (string radians) =>
    ConvertValue(radians, r => $"{r}рад => {double.RadiansToDegrees((double)r)}"));

app.MapGet("/convert_DEGtoRAD", (string degrees) =>
    ConvertValue(degrees, d => $"{d}рад => {double.DegreesToRadians((double)d)}"));

app.Run();

string ConvertValue(string input, Func<decimal, string> calculation)
{
    if (decimal.TryParse(input, out decimal result))
    {
        return calculation(result);
    }
    return "Введите корректное числовое значение!";
}