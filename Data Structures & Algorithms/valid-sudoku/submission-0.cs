public class Solution {
    public bool IsValidSudoku(char[][] board) {
        HashSet<char>[] rows = new HashSet<char>[9];
        HashSet<char>[] cols = new HashSet<char>[9];
        HashSet<char>[] boxes = new HashSet<char>[9];

        for (int i = 0; i < boxes.Length; i++) {
            rows[i] = new HashSet<char>();
            cols[i] = new HashSet<char>();
            boxes[i] = new HashSet<char>();
        }

        for (int i = 0; i < board.Length; i++) {
            for (int j = 0; j < board[i].Length; j++) {
                char c = board[i][j];
                if (c == '.') continue;
                int b = (i / 3) * 3 + (j / 3);

                if (!rows[i].Add(c)) return false;
                if (!cols[j].Add(c)) return false;
                if (!boxes[b].Add(c)) return false;
            }
        }
        return true;
    }
}
