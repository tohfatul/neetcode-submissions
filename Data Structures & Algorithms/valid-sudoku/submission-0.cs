public class Solution {
    public bool IsValidSudoku(char[][] board) {

        //check rows and columns
        for(int i=0; i<9; i++)
        {
            var rowNumbers = new HashSet<char>();
            var colNumbers = new HashSet<char>();
            for(int j=0; j<9; j++)
            {
                //check rows
                var rowNum = board[i][j];
                if(rowNum != '.')
                {
                    if(rowNum < '1' || rowNum > '9')
                    {
                        return false;
                    }

                    if(!rowNumbers.Add(rowNum)) return false;
                }
                

                //check columns
                var colNum = board[j][i];
                if(colNum != '.')
                {
                    if(colNum == '.') continue;
                    if(colNum < '1' || colNum > '9')
                    {
                        return false;
                    }

                    if(!colNumbers.Add(colNum)) return false;
                } 
            }
        }
        
        // check for sub list

        for(int row=0; row<9; row +=3)
        {
            for(int col=0; col<9; col +=3)
            {
                var numbers = new HashSet<char>();
                for(int i=row; i<row+3; i++)
                {
                    for(int j=col; j<col+3; j++)
                    {
                        var num = board[i][j];
                        if (num == '.') continue;
                        if(num<'1' || num > '9') return false;
                        if(!numbers.Add(num)) return false;
                    }
                }
            }
        }
        return true;
        
    }
}
