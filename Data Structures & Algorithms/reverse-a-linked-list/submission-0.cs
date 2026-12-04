public class Solution {
    public ListNode ReverseList(ListNode head) {
        ListNode previous = null;
        ListNode current = head;

        while (current != null) {
            ListNode nextTemp = current.next;  // 1. Save the next node before breaking the link
            current.next = previous;           // 2. Flip the arrow backward
            previous = current;                // 3. Move previous forward
            current = nextTemp;                // 4. Move current forward
        }

        return previous;  // When current hits null, previous is the new head
    }
}
