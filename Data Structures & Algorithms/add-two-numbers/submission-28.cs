/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        ListNode dummy = new ListNode(0);
        ListNode curr = dummy;

        int carry = 0;
        while (l1 != null || l2 != null || carry != 0) {
            int l1Val = l1 is null ? 0 : l1.val;
            int l2Val = l2 is null ? 0 : l2.val;

            int sum = l1Val + l2Val + carry;
            carry = sum / 10;
            int currVal = sum % 10;
            curr.next = new ListNode(currVal);
            curr = curr.next;

            if (l1 is not null) l1 = l1.next;
            if (l2 is not null) l2 = l2.next;
        }

        return dummy.next;
    }
}
