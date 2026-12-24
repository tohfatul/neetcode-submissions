public class Solution {
    public bool IsValidSudoku(char[][] board) {


        var rows = new HashSet<char>[9];
        var cols = new HashSet<char>[9];
        var boxes = new HashSet<char>[9];

        for(int i=0; i<9; i++)
        {
            rows[i] = new HashSet<char>();
            cols[i] = new HashSet<char>();
            boxes[i] = new HashSet<char>();
        }

        for(int row=0; row<9; row++)
        {
            for(int col=0; col<9; col++)
            {
                var number = board[row][col];

                if(number == '.') continue;
                if(number <'1' || number>'9') return false;

                var boxIndex = (row/3) * 3 + (col/3);

                if(!rows[row].Add(number)
                || !cols[col].Add(number)
                || !boxes[boxIndex].Add(number))
                {
                    return false;
                }
            }
        }
        
        return true;
    }
}
