/*
Title: 453. Minimum Moves to Equal Array Elements
Solution: https://leetcode.com/problems/minimum-moves-to-equal-array-elements/solutions/8597643/simplest-solution-c-time-on-space1-pleas-k5jd/
Difficulty: Easy
Approach: Reduce every element to the minimum value
Tags: Array, Math
1) Treat incrementing n - 1 elements as decrementing the remaining element.
2) Find the minimum value in the array.
3) The minimum number of moves is the sum of each value's difference from the minimum.
4) Compute that total as sum - minimum * number of elements.

Time Complexity: O(n) where n = nums.length
Space Complexity: O(1) extra space
Tip: Each move changes the total sum by one relative to the selected element. Making every element equal to the minimum gives the fewest moves.
Similar Problems: 462. Minimum Moves to Equal Array Elements II
*/
public class Solution {
    public int MinMoves(int[] nums) {
        int sum = nums.Sum(); // Get the total of all array values
        int min = nums.Min(); // Find the value every element will be reduced to
        return sum - min * nums.Length; // Sum the reductions needed to make all values equal
    }
}