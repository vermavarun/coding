/*
Title: 3736. Minimum Moves to Equal Array Elements III
Solution: https://leetcode.com/problems/minimum-moves-to-equal-array-elements-iii/solutions/8599908/simplest-solution-c-time-on-space1-pleas-r4nk/
Difficulty: Easy
Approach: Sum each element's distance from the maximum value
Tags: Array

1) Find the maximum value in the array.
2) For each number, calculate how far it is from the maximum.
3) Add each difference to the total number of moves.
4) Return the accumulated total.

Time Complexity: O(n) where n = nums.length
Space Complexity: O(1) auxiliary space
*/
public class Solution {
    public int MinMoves(int[] nums) {
        int max = nums.Max();             // Find the target value
        int result = 0;                    // Accumulate the total moves

        foreach (int num in nums) {
            result += Math.Abs(max - num); // Add this number's distance from the maximum
        }

        return result;                     // Return the total moves
    }
}