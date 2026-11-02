
/*
Title: 462. Minimum Moves to Equal Array Elements II
Solution: https://leetcode.com/problems/minimum-moves-to-equal-array-elements-ii/solutions/8598463/simplest-solution-c-time-on-log-n-space1-v3dc/
Difficulty: Medium
Approach: Use the median to minimize the sum of absolute differences
Tags: Array, Sorting

1) Sort the array.
2) Select the middle element (median) as the target.
3) Add the absolute difference between each number and the median.

Time Complexity: O(n log n)
Space Complexity: O(1) auxiliary space (excluding sorting implementation)
*/

public class Solution {
    public int MinMoves2(int[] nums) {
        Array.Sort(nums);                   // Sort the array

        int mid = nums[nums.Length / 2];    // Select the median
        int result = 0;                     // Accumulate total moves

        foreach (int num in nums) {
            result += Math.Abs(num - mid);  // Calculate moves to reach median
        }

        return result;                      // Return minimum moves
    }
}
