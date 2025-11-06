/* 2. Given the head of a singly linked list, reverse the list, and return the reversed list.
Example 1:
Input: head = [1,2,3,4,5]
Output: [5,4,3,2,1]
Example 2:
Input: head = [1,2]
Output: [2,1]
Example 3:
Input: head = []
Output: []
*/

namespace Assignment11._2._2
{
    public class ListNode
    {
        public int Value;
        public ListNode Next;

        public ListNode(int val = 0, ListNode next = null)
        {
            Value = val;
            Next = next;
        }
    }

    public class Program
    {
        public static void Main()
        {
            // Create the linked list: 1 → 2 → 3 → 4 → 5
            ListNode head = new ListNode(1,
                                new ListNode(2,
                                new ListNode(3,
                                new ListNode(4,
                                new ListNode(5)))));

            Console.WriteLine("Original list:");
            PrintList(head);

            ListNode reversed = ReverseList(head);

            Console.WriteLine("Reversed list:");
            PrintList(reversed);
        }

        // Function to reverse the linked list
        public static ListNode ReverseList(ListNode head)
        {
            ListNode prev = null;    // Previous node (starts as null)
            ListNode current = head; // Current node (starts at head)

            // Loop through the list
            while (current != null)
            {
                ListNode next = current.Next; // Store next node
                current.Next = prev;          // Reverse the link
                prev = current;               // Move prev forward
                current = next;               // Move current forward
            }

            return prev; // prev is the new head
        }

        // Utility function to print the list
        public static void PrintList(ListNode node)
        {
            while (node != null)
            {
                Console.Write(node.Value + " ");
                node = node.Next;
            }
            Console.WriteLine();
        }
    }
}
