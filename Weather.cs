public struct Weather
{
    public string City { get; set; }
    public double? Temperature { get; set; }

    public override string ToString()
    {
        if (Temperature.HasValue)
        {
            return $"{City}: {Temperature}°C";
        }
        else
        {
            return $"{City}: Нет данных";
        }
    }
}

