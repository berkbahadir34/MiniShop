namespace MiniShop.Api.Options;

public class FakeCargoSettings
{
    public int DelayMs { get; set; }          // Her isteği kaç ms bekletsin
    public double FailureRate { get; set; }   // 0.0 = hiç bozulmaz, 0.5 = yarı yarıya, 1.0 = hep bozuk
}