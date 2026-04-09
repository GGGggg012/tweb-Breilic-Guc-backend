namespace eAviaSales.Domain.Entities
{
    public class ProductData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;       // напр. "Economy Ticket"
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        // Поля специфичные для авиа-тематики
        public string Airline { get; set; } = string.Empty;    // "Sample Airline"
        public string Route { get; set; } = string.Empty;      // "Moscow (SVO) → Istanbul (IST)"
        public string FlightDate { get; set; } = string.Empty; // "28 Mar · 3h 40m · direct"
        public int Stops { get; set; } = 0;                    // 0 = прямой, 1 = с пересадкой
        public int DurationMin { get; set; } = 0;              // длительность в минутах

        public bool IsAvailable() => Stock > 0;

        public void DecreaseStock(int amount)
        {
            if (amount > Stock)
                throw new InvalidOperationException("Not enough stock");
            Stock -= amount;
        }
    }
}
