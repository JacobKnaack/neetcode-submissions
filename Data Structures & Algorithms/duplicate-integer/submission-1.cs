public class Solution {
    public bool hasDuplicate(int[] nums) {
        List<int> seen = new List<int>();
        foreach (int num in nums) {
            var index = seen.IndexOf(num);
            if (index != -1) {
                return true;
            } else {
                seen.Add(num);
            }
        }
        return false;
    }
}