/*
Title: 1791. Find Center of Star Graph
Solution: https://leetcode.com/problems/find-center-of-star-graph/solutions/8670440/simplest-solution-c-time-o1-space1-pleas-zmfv/
Difficulty: Easy
Approach: Endpoint Comparison
Tags: Array, Graph
1) Compare the two endpoint nodes from the first edge with the endpoints of the second edge.
2) The center is the node shared by both edges.
3) If the first endpoint of the first edge is also in the second edge, return it.
4) Otherwise, return the second endpoint of the first edge.

Time Complexity: O(1) because only the first two edges are examined
Space Complexity: O(1) because no extra data structure is used
Tip: In a star graph, every edge includes the center. Therefore, comparing the first two edges is enough to identify the center.
Similar Problems: 997. Find the Town Judge
*/
public class Solution {
    public int FindCenter(int[][] edges) {
        // Check whether the first endpoint of the first edge appears in the second edge
        // If it does, it is the center; otherwise, the second endpoint is the center
        return edges[0][0] == edges[1][0] || edges[0][0] == edges[1][1] ? edges[0][0] : edges[0][1];
    }
}