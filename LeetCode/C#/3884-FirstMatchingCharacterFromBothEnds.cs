/*
Title: 3884. First Matching Character From Both Ends
Solution: https://leetcode.com/problems/first-matching-character-from-both-ends/solutions/8633819/simplest-solution-c-time-on-space1-pleas-7biv/
Difficulty:
Approach: Two Pointers from Both Ends
1) Compare characters at matching distances from the start and end.
2) Return the index as soon as both characters match.
3) If no pair matches, return -1.

Time Complexity: O(n) where n = s.length
Space Complexity: O(1)
Tip: The loop only needs to check through the middle because each comparison checks a pair from both ends.
*/
public class Solution {
    public int FirstMatchingIndex(string s) {
        int pos = -1; // Default result when no matching pair is found

        for(int i=0; i<= s.Length/2; i++) { // Move inward from the two ends
            if (s[i] == s[s.Length-i-1]) // Check characters at equal distances from each end
                return i; // Return the first matching index
        } 
        return pos; // No matching pair was found
    }
}
