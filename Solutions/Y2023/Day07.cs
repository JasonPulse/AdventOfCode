using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day07 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 7;

    private enum HandType
    {
        HighCard = 1,
        OnePair = 2,
        TwoPair = 3,
        ThreeOfAKind = 4,
        FullHouse = 5,
        FourOfAKind = 6,
        FiveOfAKind = 7
    }

    private class Hand : IComparable<Hand>
    {
        public string Cards { get; set; } = "";
        public int Bid { get; set; }
        public HandType Type { get; set; }
        public bool UseJokers { get; set; }

        public int CompareTo(Hand? other)
        {
            if (other == null) return 1;

            // First compare by hand type
            int typeComparison = Type.CompareTo(other.Type);
            if (typeComparison != 0) return typeComparison;

            // If same type, compare card by card
            for (int i = 0; i < Cards.Length; i++)
            {
                int thisValue = GetCardValue(Cards[i], UseJokers);
                int otherValue = GetCardValue(other.Cards[i], UseJokers);
                int cardComparison = thisValue.CompareTo(otherValue);
                if (cardComparison != 0) return cardComparison;
            }

            return 0;
        }

        private int GetCardValue(char card, bool useJokers)
        {
            return card switch
            {
                'A' => 14,
                'K' => 13,
                'Q' => 12,
                'J' => useJokers ? 1 : 11,
                'T' => 10,
                _ => card - '0'
            };
        }
    }

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var hands = lines.Select(line => ParseHand(line, false)).ToList();
        hands.Sort();

        int totalWinnings = 0;
        for (int i = 0; i < hands.Count; i++)
        {
            totalWinnings += hands[i].Bid * (i + 1);
        }

        return totalWinnings.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var hands = lines.Select(line => ParseHand(line, true)).ToList();
        hands.Sort();

        int totalWinnings = 0;
        for (int i = 0; i < hands.Count; i++)
        {
            totalWinnings += hands[i].Bid * (i + 1);
        }

        return totalWinnings.ToString();
    }

    private Hand ParseHand(string line, bool useJokers)
    {
        var parts = line.Split(' ');
        var hand = new Hand
        {
            Cards = parts[0],
            Bid = int.Parse(parts[1]),
            UseJokers = useJokers
        };

        hand.Type = DetermineHandType(hand.Cards, useJokers);
        return hand;
    }

    private HandType DetermineHandType(string cards, bool useJokers)
    {
        var counts = cards.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        if (useJokers && counts.ContainsKey('J') && counts['J'] < 5)
        {
            int jokers = counts['J'];
            counts.Remove('J');
            
            if (counts.Any())
            {
                var mostFrequent = counts.OrderByDescending(kvp => kvp.Value).First().Key;
                counts[mostFrequent] += jokers;
            }
            else
            {
                counts['A'] = jokers; // All jokers
            }
        }

        var sortedCounts = counts.Values.OrderByDescending(x => x).ToList();

        return sortedCounts[0] switch
        {
            5 => HandType.FiveOfAKind,
            4 => HandType.FourOfAKind,
            3 => sortedCounts[1] == 2 ? HandType.FullHouse : HandType.ThreeOfAKind,
            2 => sortedCounts[1] == 2 ? HandType.TwoPair : HandType.OnePair,
            _ => HandType.HighCard
        };
    }
}