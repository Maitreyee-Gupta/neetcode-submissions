public class Solution {
    public bool hasDuplicate(int[] nums) {

        HashSet<int> seen= new HashSet<int>();
        int j=0;
        while (j<  nums.Length)
        {
            if (seen.Contains(nums[j]))
            return true;
            else
            seen.Add(nums[j]);
            j+=1;
            
        }

        return false;
    }
}