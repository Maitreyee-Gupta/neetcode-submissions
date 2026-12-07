class Solution:
    def checkNeighbour(self,i, j, grid):
        if (i<0 or i>=len(grid)):
            return
        if (j<0 or j>= len(grid[0])):
            return
        if (grid[i][j]=="0"):
            return
        else:
            grid[i][j] = "0"
        self.checkNeighbour(i+1,j,grid)
        self.checkNeighbour(i-1,j,grid)
        self.checkNeighbour(i,j+1,grid)
        self.checkNeighbour(i,j-1,grid)

    def numIslands(self, grid: List[List[str]]) -> int:
        visited = 0
        m = len(grid)
        n = len(grid[0])
        islandvisited = matrix = [[0]*n for _ in range(m)]
        print (islandvisited)
        for i in range(m):
            for j in range(n):
                if(grid[i][j] == "1"):
                    #print(grid[i][j])
                    visited = visited +1
                    self.checkNeighbour(i,j, grid)
        return visited

    
        
        