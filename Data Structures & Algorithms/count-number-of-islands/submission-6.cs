public class Solution {
    public int NumIslands(char[][] grid) {
        int j=0, k=0;
        int i=0;
        while(j<grid.Length)
        {
            k=0;
            while(k<grid[j].Length)
            {
                if(grid[j][k]=='0')
                {
                    k++;
                    continue;
                }
                grid = makeNeighboursz(grid,j,k);
                k++;
                //Console.WriteLine(j+""+k);
                i++;
            }
            j++;
        }
        return i;
    }
    public char[][] makeNeighboursz(char[][] grid, int j, int k)
    {
        if(j==grid.Length || k== grid[0].Length || j<0 || k<0)
        return grid;
        if (grid[j][k]=='0')
        return grid;
        grid[j][k]='0';
        
        grid = makeNeighboursz(grid, j+1,k);
        grid = makeNeighboursz(grid,j,k+1);
        grid = makeNeighboursz(grid,j,k-1);
        grid = makeNeighboursz(grid,j-1,k);
        return grid;
    }
}



