using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum HandRank
{
    HighCard,
    OnePair,
    TwoPair,
    ThreeOfAKind,
    Straight,
    Flush,
    FullHouse,
    FourOfAKind,
    StraightFlush,
    RoyalFlush
}

public static class PokerHandEvaluator
{
    public class PokerHandResult
    {
        public HandRank Rank;
        public List<int> RelevantRanks;

        public PokerHandResult(HandRank rank, List<int> ranks)
        {
            Rank = rank;
            RelevantRanks = ranks;
        }
    }
    public static PokerHandResult Evaluate(List<Card> playerHand, List<Card> communityCards)
    {
        List<Card> allCards = new List<Card>();
        allCards.AddRange(playerHand);
        allCards.AddRange(communityCards);

        if (IsRoyalFlush(allCards)) return new PokerHandResult(HandRank.RoyalFlush, new List<int> { 14, 13, 12, 11, 10 });
        if (IsStraightFlush(allCards)) return new PokerHandResult(HandRank.StraightFlush, GetStraightFlushKickers(allCards));
        if (IsFourOfAKind(allCards)) return new PokerHandResult(HandRank.FourOfAKind, GetRankCounts(allCards, 4));
        if (IsFullHouse(allCards)) return new PokerHandResult(HandRank.FullHouse, GetFullHouseRanks(allCards));
        if (IsFlush(allCards)) return new PokerHandResult(HandRank.Flush, GetFlushRanks(allCards));
        if (IsStraight(allCards)) return new PokerHandResult(HandRank.Straight, GetStraightRanks(allCards));
        if (IsThreeOfAKind(allCards)) return new PokerHandResult(HandRank.ThreeOfAKind, GetRankCounts(allCards, 3));
        if (IsTwoPair(allCards)) return new PokerHandResult(HandRank.TwoPair, GetTwoPairRanks(allCards));
        if (IsOnePair(allCards)) return new PokerHandResult(HandRank.OnePair, GetPairAndKickers(allCards));

        return new PokerHandResult(HandRank.HighCard, GetHighCards(allCards));
    }

    private static bool IsOnePair(List<Card> cards)
    {
        var rankGroups = cards.GroupBy(c => c.rank)
            .Select(g => g.Count())
            .ToList();

        return rankGroups.Count(count => count == 2) == 1;
    }
    private static bool IsTwoPair(List<Card> cards)
    {
        var rankGroups = cards.GroupBy(c => c.rank)
            .Where(g => g.Count() == 2)
            .ToList();

        return rankGroups.Count >= 2;
    }
    private static bool IsThreeOfAKind(List<Card> cards)
    {
        return cards.GroupBy(c => c.rank)
            .Any(g => g.Count() == 3);
    }
    private static bool IsStraight(List<Card> cards)
    {
        var distinctRanks = cards
        .Select(c => (int)c.rank)
        .Distinct()
        .ToList();

        if (distinctRanks.Contains(14))
            distinctRanks.Add(1);

        distinctRanks.Sort();

        int consecutive = 1;
        for (int i = 1; i < distinctRanks.Count; i++)
        {
            if (distinctRanks[i] == distinctRanks[i - 1] + 1)
            {
                consecutive++;
                if (consecutive >= 5)
                {
                    return true;
                }
            }
            else
            {
                consecutive = 1;
            }
        }
        return false;
    }
    private static bool IsFlush(List<Card> cards)
    {
        return cards.GroupBy(c => c.suit)
            .Any(g => g.Count() >= 5);
    }
    private static bool IsFullHouse(List<Card> cards)
    {
        var rankGroups = cards.GroupBy(c => c.rank)
            .OrderByDescending(g => g.Count())
            .ToList();

        bool hasThree = rankGroups.Any(g => g.Count() >= 3);
        bool hasPair = rankGroups.Where(g => g.Count() >= 2)
            .SkipWhile(g => g.Count() >= 3)
            .Any();

        return hasThree && hasPair;
    }
    private static bool IsFourOfAKind(List<Card> cards)
    {
        return cards.GroupBy(c => c.rank)
            .Any(g => g.Count() == 4);
    }
    private static bool IsStraightFlush(List<Card> cards)
    {
        var suitGroups = cards.GroupBy(c => c.suit);

        foreach (var group in suitGroups)
        {
            if (group.Count() >= 5)
            {
                var suitedCards = group.Select(c => (int)c.rank).Distinct().OrderBy(x => x).ToList();

                if (suitedCards.Contains(14))
                    suitedCards.Insert(0, 1);

                int consecutive = 1;
                for (int i = 1; i < suitedCards.Count; i++)
                {
                    if (suitedCards[i] == suitedCards[i - 1] + 1)
                    {
                        consecutive++;
                        if (consecutive >= 5)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        consecutive = 1;
                    }
                }
            }
        }
        return false;
    }
    public static bool IsRoyalFlush(List<Card> cards)
    {
        var suitGroups = cards.GroupBy(c => c.suit);

        foreach (var group in suitGroups)
        {
            var ranks = group.Select(c => (int)c.rank).ToList();

            if (ranks.Contains(10) &&
                ranks.Contains(11) &&
                ranks.Contains(12) &&
                ranks.Contains(13) &&
                ranks.Contains(14))
            {
                return true;
            }
        }
        return false;
    }
    public static bool IsHighCard(List<Card> cards)
    {
        return true;
    }

    private static List<int> GetPairAndKickers(List<Card> cards)
    {
        var pairGroup = cards.GroupBy(c => c.rank)
                         .Where(g => g.Count() == 2)
                         .OrderByDescending(g => (int)g.Key)
                         .FirstOrDefault();

        if (pairGroup == null) return new List<int>();

        int pairRank = (int)pairGroup.Key;

        var kickers = cards
            .Where(c => (int)c.rank != pairRank)
            .Select(c => (int)c.rank)
            .Distinct()
            .OrderByDescending(r => r)
            .Distinct()
            .Take(3)
            .ToList();

        var result = new List<int> { pairRank };
        result.AddRange(kickers);
        return result;
    }
    private static List<int> GetRankCounts(List<Card> cards, int count)
    {
        return cards.GroupBy(c => c.rank)
            .Where(g => g.Count() == count)
            .Select(g => (int)g.Key)
            .OrderByDescending(x => x)
            .ToList();
    }
    private static List<int> GetFullHouseRanks(List<Card> cards)
    {
        var groups = cards.GroupBy(c => c.rank)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => (int)g.Key)
            .ToList();

        var threeGroup = groups.FirstOrDefault(g => g.Count() >= 3);
        int three = threeGroup != null ? (int)threeGroup.Key : 0;

        int pair = groups
            .Where(g => g.Key != threeGroup?.Key && g.Count() >= 2)
            .Select(g => (int)g.Key)
            .FirstOrDefault();

        return new List<int> { three, pair };
    }
    private static List<int> GetFlushRanks(List<Card> cards)
    {
        var flushSuit = cards.GroupBy(c => c.suit).FirstOrDefault(g => g.Count() >= 5);
        return flushSuit?.Select(c => (int)c.rank).OrderByDescending(x => x).Take(5).ToList() ?? new List<int>();
    }
    private static List<int> GetStraightRanks(List<Card> cards)
    {
        var values = cards.Select(c => (int)c.rank).Distinct().ToList();
        if (values.Contains(14)) values.Add(1);
        values.Sort();

        List<int> sequence = new List<int>();
        int consecutive = 1;
        sequence.Add(values[0]);

        for (int i = 1; i < values.Count; i++)
        {
            if (values[i] == values[i - 1] + 1)
            {
                sequence.Add(values[i]);
                consecutive++;
                if (consecutive >= 5)
                {
                    return sequence.Skip(sequence.Count - 5).OrderByDescending(x => x).ToList();
                }
            }
            else
            {
                consecutive = 1;
                sequence.Clear();
                sequence.Add(values[i]);
            }
        }
        return new List<int>();
    }
    private static List<int> GetTwoPairRanks(List<Card> cards)
    {
        var pairs = cards.GroupBy(c => c.rank)
            .Where(g => g.Count() == 2)
            .OrderByDescending(g => (int)g.Key)
            .ToList();

        if (pairs.Count < 2)
        {
            return new List<int>();
        }

        int highPair = (int)pairs[0].Key;
        int lowPair = (int)pairs[1].Key;

        var kicker = cards
            .Where(c => (int)c.rank != highPair && (int)c.rank != lowPair)
            .Select(c => (int)c.rank)
            .OrderByDescending(x => x)
            .FirstOrDefault();

        return new List<int> { highPair, lowPair, kicker };
    }
    private static List<int> GetHighCards(List<Card> cards)
    {
        return cards
            .Select(c => (int)c.rank)
            .OrderByDescending(x => x)
            .Distinct()
            .Take(5)
            .ToList();
    }
    private static List<int> GetStraightFlushKickers(List<Card> cards)
    {
        var suitGroups = cards.GroupBy(c => c.suit);
        foreach (var group in suitGroups)
        {
            if (group.Count() >= 5)
            {
                var values = group.Select(c => (int)c.rank).Distinct().ToList();
                if (values.Contains(14)) values.Add(1);
                values.Sort();

                List<int> sequence = new List<int>();
                int consecutive = 1;
                sequence.Add(values[0]);

                for (int i = 1; i < values.Count; i++)
                {
                    if (values[i] == values[i - 1] + 1)
                    {
                        sequence.Add(values[i]);
                        consecutive++;
                        if (consecutive >= 5)
                        {
                            return sequence.Skip(sequence.Count - 5).Reverse().ToList();
                        }
                    }
                    else
                    {
                        consecutive = 1;
                        sequence.Clear();
                        sequence.Add(values[i]);
                    }
                }
            }
        }
        return new List<int>();
    }
}