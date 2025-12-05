public class Card
{
    public int Rank { get; private set; }
    public string Suit { get; private set; }

    public Card(int rank, string suit)
    {
        Rank = rank;
        Suit = suit;
    }

    public override string ToString()
    {
        string rankString = Rank.ToString();
        rankString = rankString == "1" ? "A" : rankString;
        rankString = rankString == "11" ? "J" : rankString;
        rankString = rankString == "12" ? "Q" : rankString;
        rankString = rankString == "13" ? "K" : rankString;
        return $"card{Suit}{rankString}";
    }
}
