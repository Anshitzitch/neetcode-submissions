public class Solution {
    public bool IsNStraightHand(int[] hand, int groupSize) {
        if (hand.Length % groupSize != 0) {
            return false;
        }

        SortedDictionary<int, int> sort = [];

        for (int index = 0; index < hand.Length; index++) {
            int card = hand[index];
            if (sort.ContainsKey(card)) {
                sort[card]++;
            } else {
                sort[card] = 1;
            }
        }

        while (sort.Count > 0) {
            int firstCard = sort.First().Key;

            for (int i = 0; i < groupSize; i++) {
                int currentCard = firstCard + i;

                if (!sort.ContainsKey(currentCard)) {
                    return false;
                }

                sort[currentCard]--;
                if (sort[currentCard] == 0) {
                    sort.Remove(currentCard);
                }
            }
        }

        return true;
    }
}
