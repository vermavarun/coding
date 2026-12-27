/*
Title: 3894. Traffic Signal Color
Solution: https://leetcode.com/problems/traffic-signal-color/solutions/8663241/simplest-solution-c-time-o1-space1-pleas-s6rd/
Difficulty: Easy
Approach: Direct Conditional Mapping
Tags: Conditional Statements
1) Check whether the timer equals zero and return Green.
2) Check whether the timer equals thirty and return Orange.
3) Check whether the timer is greater than thirty and at most ninety and return Red.
4) Return Invalid for all values that do not match the traffic signal ranges.

Time Complexity: O(1)
Space Complexity: O(1)
Tip: Handle each timer range in a fixed sequence of conditions so the appropriate signal color is determined with constant work.
Similar Problems: 3893. Signal Priority, 3895. Traffic Light State
*/
public class Solution
{
    public string TrafficSignal(int timer)
    {
        if (timer == 0) return "Green"; // Green is shown when the timer is zero
        if (timer == 30) return "Orange"; // Orange is shown when the timer is thirty
        if (timer > 30 && timer <= 90) return "Red"; // Red is shown from 31 through 90 seconds
        return "Invalid"; // Return Invalid for unsupported timer values
    }
}