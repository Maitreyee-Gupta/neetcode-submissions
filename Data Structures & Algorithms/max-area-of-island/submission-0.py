class Solution:
    def getArea(self, i, j, grid):
        
        if(i<0 or i>=len(grid)):
            return 0
        if (j<0 or j>=len(grid[0])):
            return 0
        if (grid[i][j]==0):
            return 0
        else:
            grid[i][j]=0
            area = 1 + self.getArea(i+1,j,grid)+ self.getArea(i-1,j,grid)+ self.getArea(i,j-1,grid)+ self.getArea(i,j+1,grid)
        return area
        
    def maxAreaOfIsland(self, grid: List[List[int]]) -> int:
        m = len(grid)
        n = len(grid[0])
        area = 0
        for i in range (m):
            for j in range (n):
                if (grid[i][j]==1):
                    newArea = self.getArea(i, j, grid)
                    if (area<newArea):
                        area = newArea
        return area


        