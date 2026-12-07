public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int,int> seen = new Dictionary<int,int>();
        int j=0;
        while(j<nums.Length)
        {
            int a =0;
            if(seen.TryGetValue(target-nums[j],out a))
            {
                int[] arr= new int[]{a,j};
                return arr;
            }

            seen.Add(nums[j],j);
            j+=1;
        }
                return Array.Empty<int>();   // ✅ all paths now return

    }

}