using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Project
{
    public partial class Form1 : Form
    {
        int mode = 0;
        int turn = 0;
        Button[,] b;
        int[,] intarray;
        int q;
        int[,] scorevalue;
        int[,] scorevaluebig;
        int[,] big;
        int[,] bigA;
        int count;
        public Form1()//nothing i care about
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)//nothing
        {
        }
        private int[,] scorevalueplacing(int[,] array, int[,] sv, int q)//makes sv array
        {
            int full = 0;
            for (int i = 0; i < array.GetLength(1); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    full = 0;
                    #region svInitial
                    if (i == j)
                    {
                        if (array[i, j] == 1)
                        {
                            sv[i, j] = -3;
                        }
                        if (array[i, j] == 2)
                        {
                            sv[i, j] = 3;
                        }
                    }
                    else
                    {
                        if (array[i, j] == 1)
                        {
                            sv[i, j] = -2;
                        }
                        if (array[i, j] == 2)
                        {
                            sv[i, j] = 2;
                        }
                    }
                    if (i == (q - i) + 1)
                    {
                        if (array[i, j] == 1)
                        {
                            sv[i, j] = -4;
                        }
                        if (array[i, j] == 2)
                        {
                            sv[i, j] = 4;
                        }
                    }
                    #endregion
                    #region HowManyRezef
                    int rezefcounter = 0;
                    int rezefplayer = 0;
                    int rezefai = 0;
                    for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)
                    {
                        rezefplayer = 0;
                        rezefai = 0;
                        for (int y = Math.Abs(j % q - j); y < Math.Abs(j % q - j) + q; y++)
                        {
                            if (array[x, y] == 1)
                            {
                                rezefplayer++;
                                full--;
                            }
                            if (array[x, y] == 2)
                            {
                                rezefai++;
                                full++;
                            }
                        }
                        #region 1
                        if (rezefplayer == q)
                        {
                            rezefcounter++;
                        }
                        else if (rezefplayer == q - 1 && rezefai == 0)
                        {
                            rezefcounter = rezefcounter - q;
                        }
                        else if (rezefplayer < q - 1 && rezefai != q - rezefplayer)
                        {
                            rezefcounter++;
                        }
                        if (rezefai == q)
                        {
                            rezefcounter--;
                        }
                        else if (rezefai == q - 1 && rezefplayer == 0)
                        {
                            rezefcounter = rezefcounter - q;
                        }
                        else if (rezefai < q - 1 && rezefplayer != q - rezefai)
                        {
                            rezefcounter--;
                        }
                        #endregion
                    }
                    rezefplayer = 0;
                    rezefai = 0;
                    for (int y = Math.Abs(j % q - j); y < (Math.Abs(j % q - j) + q); y++)
                    {
                        rezefplayer = 0;
                        rezefai = 0;
                        for (int x = Math.Abs(i % q - i); x < Math.Abs(i % q - i) + q; x++)
                        {
                            if (array[x, y] == 2)
                            {
                                rezefai++;
                            }
                            if (array[x, y] == 1)
                            {
                                rezefplayer++;
                            }
                        }
                        #region 2
                        if (rezefplayer == q)
                        {
                            rezefcounter++;
                        }
                        else if (rezefplayer == q - 1 && rezefai == 0)
                        {
                            rezefcounter = rezefcounter - q;
                        }
                        else if (rezefplayer < q - 1 && rezefai != q - rezefplayer)
                        {
                            rezefcounter++;
                        }
                        if (rezefai == q)
                        {
                            rezefcounter--;
                        }
                        else if (rezefai == q - 1 && rezefplayer == 0)
                        {
                            rezefcounter = rezefcounter - q;
                        }
                        else if (rezefai < q - 1 && rezefplayer != q - rezefai)
                        {
                            rezefcounter--;
                        }
                        #endregion
                    }

                    rezefplayer = 0;
                    rezefai = 0;
                    //  if (i == j)//do i really need this if??
                    //{
                    for (int y = Math.Abs(j % q - j), x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q) && y < (Math.Abs(j % q - j) + q); x++, y++)
                    {
                        if (array[x, y] == 2)
                        {
                            rezefai++;
                        }
                        if (array[x, y] == 1)
                        {
                            rezefplayer++;
                        }
                    }
                    #region 3
                    if (rezefplayer == q)
                    {
                        rezefcounter++;
                    }
                    else if (rezefplayer == q - 1 && rezefai == 0)
                    {
                        rezefcounter = rezefcounter - q;
                    }
                    else if (rezefplayer < q - 1 && rezefai != q - rezefplayer)
                    {
                        rezefcounter++;
                    }
                    if (rezefai == q)
                    {
                        rezefcounter--;
                    }
                    else if (rezefai == q - 1 && rezefplayer == 0)
                    {
                        rezefcounter = rezefcounter - q;
                    }
                    else if (rezefai < q - 1 && rezefplayer != q - rezefai)
                    {
                        rezefcounter--;
                    }
                    #endregion
                    //     }
                    //   if (i == q - j - 1)
                    // {
                    for (int y = (Math.Abs(j % q - j) + q) - 1, x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q) && y >= Math.Abs(j % q - j); x++, y--)
                    {
                        if (array[x, y] == 2)
                        {
                            rezefai++;
                        }
                        if (array[x, y] == 1)
                        {
                            rezefplayer++;
                        }
                    }
                    #region 4
                    if (rezefplayer == q)
                    {
                        rezefcounter++;
                    }
                    else if (rezefplayer == q - 1 && rezefai == 0)
                    {
                        rezefcounter = rezefcounter - q;
                    }
                    else if (rezefplayer < q - 1 && rezefai != q - rezefplayer)
                    {
                        rezefcounter++;
                    }
                    if (rezefai == q)
                    {
                        rezefcounter--;
                    }
                    else if (rezefai == q - 1 && rezefplayer == 0)
                    {
                        rezefcounter = rezefcounter - q;
                    }
                    else if (rezefai < q - 1 && rezefplayer != q - rezefai)
                    {
                        rezefcounter--;
                    }
                    #endregion
                    //  }
                    #endregion
                    if (full==q*q||full==-q*q)
                    {
                        sv[i, j] = 0;
                    }
                    else
                    {
                        sv[i, j] = sv[i, j] - rezefcounter;
                    }
                }
            }
            return sv;
        }
        private int[] rezef(int i, int j, int l,int q, int[,] array)//check for rezef if there isnt returns -1
        {
            int[] ret = new int[2];
            int rezefb = 0;
            for (int y = Math.Abs(j%q-j) ; y < (Math.Abs(j % q - j) + q); y++)//CHECKS THE BOARD IN THIS DIRECTION  //----->
            {                                                                                                       //----->
                rezefb = 0;                                                                                         //----->
                for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)
                {
                    if ((x + 1) < (q * q) && y < (q * q) && array[x + 1, y] == array[x, y] && array[x, y] != 0 && array[x, y] != 5)
                    {
                        rezefb++;
                        if (array[x,y]==1)
                        {
                            ret[1] = 1;
                        }
                        else if (array[x, y] == 2)
                        {
                            ret[1] = 2;
                        }
                        if (rezefb == l - 1)
                        {
                            ret[0] = 1;
                            return ret;
                        }
                    }
                    else break;
                }  
            }
            rezefb = 0;
            for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)//CHECKS THE BOARD IN THIS DIRECTION // | | |
            {                                                                                                         // | | |
            rezefb = 0;                                                                                               // ↓ ↓ ↓
            for (int y = Math.Abs(j % q - j); y < (Math.Abs(j % q - j) + q); y++)
                {
                    if ((y + 1) < (q * q) && x < (q * q) && array[x, y + 1] == array[x, y] && array[x, y] != 0 && array[x, y] != 5)
                    {
                        rezefb++;
                        if (array[x, y] == 1)
                        {
                            ret[1] = 1;
                        }
                        else if (array[x, y] == 2)
                        {
                            ret[1] = 2;
                        }
                        if (rezefb == l - 1)
                        {
                            ret[0] = 1;
                            return ret;
                        }
                    }
                    else break;
                }
            }
            rezefb = 0;
            for (int y = Math.Abs(j % q - j), x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q) && y < (Math.Abs(j % q - j) + q); x++, y++)
            {
                if ((y + 1) < (q * q) && x + 1 < (q * q) && array[x + 1, y + 1] == array[x, y] && array[x, y] != 0 && array[x, y] != 5)
                {
                    rezefb++;
                    if (array[x, y] == 1)
                    {
                        ret[1] = 1;
                    }
                    else if (array[x, y] == 2)
                    {
                        ret[1] = 2;
                    }
                    if (rezefb == l - 1)
                    {
                        ret[0] = 1;
                        return ret;
                    }
                }
                else break;
            }
            rezefb = 0;
            for (int y = (Math.Abs(j % q - j) + q)-1, x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q) && y >= Math.Abs(j % q - j); x++, y--)
            {
                if ((y - 1) > (-1) && x + 1 < (q * q) && array[x + 1, y - 1] == array[x, y] && array[x, y] != 0 && array[x, y] != 5)
                {
                     rezefb++;
                     if (array[x, y] == 1)
                     {
                         ret[1] = 1;
                     }
                     else if (array[x, y] == 2)
                     {
                         ret[1] = 2;
                     }
                     if (rezefb == l - 1)
                     {
                         ret[0] = 1;
                         return ret;
                     }
                }
                else break;
            }
            ret[1] = 0;
            ret[0] = -1;
            return ret;
        }
        private int[,] coloronint (int[,] board,int i , int j,int q, int copyturn)//move only on int array
        {
            int black = 0;
            int torq = 0;
            //for (int x = 0; x < q; x++)
            //{
            //    for (int y = 0; y < q; y++)
            //    {
            //        bigA[x, y] = 0;
            //    }
            //}
                for (int x = 0; x < (q * q); x++)//MAKES THE WHOLE BOARD DISABLED
                {
                    for (int y = 0; y < (q * q); y++)
                    {
                        if (board[x,y]==5)
                        {
                            board[x, y] = 0;
                        }
                    }
                }
                int[] isthererezef = rezef(i, j, q, q, board);//CHECK TO SEE IF THERES A SEQUENCE IN THE SMALL SQUARE YOU PLACED IN ONE OF ITS COORDINATES
                if (isthererezef[0] == 1)
                {
                    for (int y = Math.Abs(j % q - j); y < (Math.Abs(j % q - j) + q); y++)//IF THERE IS A SEQUENCE IT SCANS THE LITTLE BOARD IT IS IN
                    {
                        for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)
                        {
                            if (copyturn == 1)//ACCORDING TO THE TURN, IT COLORS THE BOARD AND CHANGES THE BIG ARRAY VALUE THERE
                            {
                                board[x, y] = 1;//instead of turn send an int that says which color it is
                                black++;
                           //     bigA[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 1;
                            }
                            else
                            {
                                board[x, y] = 2;
                                torq++;
                           //     bigA[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 2;
                            }
                        }
                    }
                }
                if (torq + black != q * q)//IF THERES STILL ROOM TO PLACE THINGS ON THE LITTLE BOARD IT ENABELS ONLY IT
                {
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            if (board[x, y] == 0)
                            {
                                board[x, y] = 5;
                            }
                        }
                    }
                }
                else//IF THERES NO ROOM ON THE LITTLE BOARD IT CHECK 2 THING BEFORE IT CAN ENABLE EVERYTHING
                {
                    black = 0;
                    torq = 0;
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            if (board[x, y] == 1)//checks if next small board is full
                            {
                                black++;
                            }
                            else if (board[x, y] == 2)
                            {
                                torq++;
                            }
                        }
                    }
                    if (black + torq == q * q)//IF NEXT SMALL BOARD IS FULL IT ENABLES EVERYTHING
                    {
                        for (int x = 0; x < (q * q); x++)
                        {
                            for (int y = 0; y < (q * q); y++)
                            {
                                if (board[x, y] == 0)
                                {
                                    board[x, y] = 5;
                                }
                            }
                        }
                    }
                    else//IF NEXT SMALL BOARD ISNT FULL IT ENABLES ONLY IT
                    {
                        for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                        {
                            for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                            {
                                if (board[x, y] == 0)
                                {
                                    board[x, y] = 5;
                                }
                            }
                        }
                    }
                }
                black = 0;
                torq = 0;
                for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//IT CHECKS IT IN THE NEXT BOARD IF IT POSSIBLE TO PLACE IN
                {
                    for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)//SCANS IT FOR COLOR COUNT
                    {
                        if (board[x, y] == 1)
                        {
                            black++;
                        }
                        if (board[x, y] == 2)
                        {
                            torq++;
                        }
                    }
                }
                if (torq + black != q * q)//POSSIBLE TO PLACE IN CUZ THERES ROOM LEFT
                {
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//ENABLES ONLT IT
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            if (board[x, y] == 0)
                            {
                                board[x, y] = 5;
                            }
                        }
                    }
                }
                else//IF IT IS NOT POSSIBLE TO PLACE IN IT ENABLES EVERYTHING
                {
                    for (int x = 0; x < (q * q); x++)
                    {
                        for (int y = 0; y < (q * q); y++)
                        {
                            if (board[x, y] == 0)
                            {
                                board[x, y] = 5;
                            }
                        }
                    }
                }
            for (int x = 0; x < q; x++)
            {
                for (int y = 0; y < q; y++)
                {
                    bigA[x, y] = 0;
                }
            }
            for (int x= 0; x < q * q; x = x + q)
            {
                for (int y = 0; y < q * q; y = y + q)
                {
                    int[] temp = rezef(x, y, q, q, board);//CHECK TO SEE IF THERES A SEQUENCE IN THE SMALL SQUARE YOU PLACED IN ONE OF ITS COORDINATES
                    if (temp[0] == 1)
                    {
                        if (temp[1] == 1)
                        {
                            bigA[(Math.Abs(x % q - x)) / q, (Math.Abs(y % q - y)) / q] = 1;
                        }
                        else
                        {
                            bigA[(Math.Abs(x % q - x)) / q, (Math.Abs(y % q - y)) / q] = 2;
                        }
                    }
                }
            }
            return board;
        }
        private void playervplayer(int q, int i, int j)
        {
            int black = 0;
            int torq = 0;
            if (b[i, j].BackColor == Color.White)//ONLY IF ITS WHITE IT IS LEGAL TO PLACE IT
            {
                if (turn % 2 == 0)//CHECKS TURN
                {
                    b[i, j].BackColor = Color.Black;
                    intarray[i, j] = 1;//1=black
                    turn++;
                }
                else
                {
                    b[i, j].BackColor = Color.Turquoise;
                    intarray[i, j] = 2;//2=blue
                    turn++;
                }
                for (int x = 0; x < (q * q); x++)//MAKES THE WHOLE BOARD DISABLED
                {
                    for (int y = 0; y < (q * q); y++)
                    {
                        b[x, y].Enabled = false;
                    }
                }
                int[] isthererezef = rezef(i, j, q, q, intarray);//CHECK TO SEE IF THERES A SEQUENCE IN THE SMALL SQUARE YOU PLACED IN ONE OF ITS COORDINATES
                if (isthererezef[0] == 1)
                {
                    for (int y = Math.Abs(j % q - j); y < (Math.Abs(j % q - j) + q); y++)//IF THERE IS A SEQUENCE IT SCANS THE LITTLE BOARD IT IS IN
                    {
                        for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)
                        {
                            if (turn % 2 == 1)//ACCORDING TO THE TURN, IT COLORS THE BOARD AND CHANGES THE BIG ARRAY VALUE THERE
                            {
                                b[x, y].BackColor = Color.Black;
                                //intarray[i, j] = 1;
                                intarray[x, y] = 1;
                                black++;
                                big[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 1;
                            }
                            else
                            {
                                b[x, y].BackColor = Color.Turquoise;
                                //intarray[i, j] = 2;
                                intarray[x, y] = 2;
                                torq++;
                                big[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 2;
                            }
                        }
                    }
                }
                if (torq + black != q * q)//IF THERES STILL ROOM TO PLACE THINGS ON THE LITTLE BOARD IT ENABELS ONLY IT
                {
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            b[x, y].Enabled = true;
                        }
                    }
                }
                else//IF THERES NO ROOM ON THE LITTLE BOARD IT CHECK 2 THING BEFORE IT CAN ENABLE EVERYTHING
                {
                    black = 0;
                    torq = 0;
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            if (intarray[x, y] == 1)//checks if next small board is full
                            {
                                black++;
                            }
                            else if (intarray[x, y] == 2)
                            {
                                torq++;
                            }
                        }
                    }
                    if (black + torq == q * q)//IF NEXT SMALL BOARD IS FULL IT ENABLES EVERYTHING
                    {
                        for (int x = 0; x < (q * q); x++)
                        {
                            for (int y = 0; y < (q * q); y++)
                            {
                                b[x, y].Enabled = true;
                            }
                        }
                    }
                    else//IF NEXT SMALL BOARD ISNT FULL IT ENABLES ONLY IT
                    {
                        for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                        {
                            for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                            {
                                b[x, y].Enabled = true;
                            }
                        }
                    }
                }
                black = 0;
                torq = 0;
                for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//IT CHECKS IT IN THE NEXT BOARD IF IT POSSIBLE TO PLACE IN
                {
                    for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)//SCANS IT FOR COLOR COUNT
                    {
                        if (b[x, y].BackColor == Color.Black)
                        {
                            black++;
                        }
                        if (b[x, y].BackColor == Color.Turquoise)
                        {
                            torq++;
                        }
                    }
                }
                if (torq + black != q * q)//POSSIBLE TO PLACE IN CUZ THERES ROOM LEFT
                {
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//ENABLES ONLT IT
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                        {
                            b[x, y].Enabled = true;
                        }
                    }
                }
                else//IF IT IS NOT POSSIBLE TO PLACE IN IT ENABLES EVERYTHING
                {
                    for (int x = 0; x < (q * q); x++)
                    {
                        for (int y = 0; y < (q * q); y++)
                        {
                            b[x, y].Enabled = true;
                        }
                    }
                }
            }
            torq = 0;
            black = 0;
            for (int x = 0; x < q; x++)//SCANS BIG BOARD AND COUNTS HOW MANY SMALL WINS THERE ARE
            {
                for (int y = 0; y < q; y++)
                {
                    if (big[x, y] == 1)
                    {
                        black++;
                    }
                    else if (big[x, y] == 2)
                    {
                        torq++;
                    }
                }
            }
            if (rezef(i / q, j / q, q, q, big)[0] == 1)//CHECKS TO SEE IF THERE IS SEQUENCE ON THE BIG BOARD
            {
                if (rezef(i / q, j / q, q, q, big)[1] == 1)
                {
                    MessageBox.Show("BLACK WIN");//IF SO YOU WIN
                }
                if (rezef(i / q, j / q, q, q, big)[1] == 2)
                {
                    MessageBox.Show("BLUE WIN");//IF SO YOU WIN
                }
                
            }
            else // IF NOT CHECK IF ITS FULL
            {
                if (black + torq == q * q)//IF ITS FULL BUT NO SEQUENCE, ITS A DRAW
                {
                    MessageBox.Show("TIED");
                }
            }
        }
        private int[] whatmovesarethere(int[,] originboard, int q, int count, int copyturn)//for ai
        {
            #region definitions
            int[,] copyBoard = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardA = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardC = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] copyBoardB = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[,] vcopyBoard = new int[originboard.GetLength(0), originboard.GetLength(1)];
            int[] retArray = new int[2];
            int[] maarach = new int[2];
            retArray[0] = 0;
            retArray[1] = 0;
            int[] scorenow = new int[3];
            scorenow[0] = 0;
            scorenow[1] = 0;
            scorenow[2] = 0;
            int[] scorenowC = new int[3];
            scorenowC[0] = 0;
            scorenowC[1] = 0;
            scorenowC[2] = 0;
            int[] scorenowA = new int[3];
            scorenowA[0] = 0;
            scorenowA[1] = 0;
            scorenowA[2] = 0;
            int[] scorenowB = new int[3];
            scorenowB[0] = 0;
            scorenowB[1] = 0;
            scorenowB[2] = 0;
            int[] prev = new int[3];
            int[] prevA = new int[3];
            int[] prevB = new int[3];
            int[] prevC = new int[3];
            #endregion
            prev[0] = -1000000000;
            prev[1] = 0;
            prev[2] = 0;
            for (int i = 0; i < b.GetLength(1); i++)
            {
                for (int j = 0; j < b.GetLength(1); j++)
                {
                    for (int shura = 0; shura < b.GetLength(1); shura++)
                    {
                        for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                        {
                            copyBoard[shura, amuda] = originboard[shura, amuda];
                        }
                    }
                    if (copyBoard[i, j] == 5)
                    {
                        copyBoard[i, j] = 2;
             //           copyturn++;
                        copyBoard = coloronint(copyBoard, i, j, q, 2);

                        prevA[0] = 1000000000;
                        prevA[1] = 0;
                        prevA[2] = 0;
                        int sdidnothappensorry = prevA[0];

                        #region turnA
                 //       turn++;
                        for (int iA = 0; iA < b.GetLength(1); iA++)
                        {
                            for (int jA = 0; jA < b.GetLength(1); jA++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardA[shura, amuda] = copyBoard[shura, amuda];
                                    }
                                }
                                if (copyBoardA[iA, jA] == 5)
                                {
                                    copyBoardA[iA, jA] = 1;
        //                            copyturn++;
                                    copyBoardA = coloronint(copyBoardA, iA, jA, q, 1);
                                    //here i check whats the best blue move and do it
                                    prevB[0] = -100000000;
                                    prevB[1] = 0;
                                    prevB[2] = 0;

                                    #region turnB
                        //            turn++;
                                    for (int iB = 0; iB< b.GetLength(1); iB++)
                                    {
                                        for (int jB= 0; jB < b.GetLength(1); jB++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                                }
                                            }
                                            if (copyBoardB[iB, jB] == 5)
                                            {
                                                copyBoardB[iB, jB] = 2;
                                                copyBoardB = coloronint(copyBoardB, iB, jB, q, 2);
                                                // than check best red move and do it

                                                prevC[0] = 1000000000;
                                                prevC[1] = 0;
                                                prevC[2] = 0;

                                                #region turnC
              //                                  turn++;
                                                for (int iC = 0; iC < b.GetLength(1); iC++)
                                                {
                                                    for (int jC = 0; jC < b.GetLength(1); jC++)
                                                    {
                                                        for (int shura = 0; shura < b.GetLength(1); shura++)
                                                        {
                                                            for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                            {
                                                                copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                            }
                                                        }
                                                        if (copyBoardC[iC, jC] == 5)
                                                        {
                                                            copyBoardC[iC, jC] = 1;
                                                            copyBoardC = coloronint(copyBoardC, iC, jC, q, 1);
                                                            scorenowC[0] = score(copyBoardC, q);
                                                            scorenowC[1] = iC;
                                                            scorenowC[2] = jC;


                                                            if (scorenowC[0] < prevC[0])
                                                            {
                                                                prevC[0] = scorenowC[0];
                                                                prevC[1] = scorenowC[1];
                                                                prevC[2] = scorenowC[2];
                                                            }
                                                        }
                                                    }
                                                }
                                                #endregion
                                                copyBoardB[prevC[1], prevC[2]] = 1;
                                                copyBoardB = coloronint(copyBoardB, prevC[1], prevC[2], q, 1);
           //                                     turn--;


                                                scorenowB[0] = score(copyBoardB, q);
                                                scorenowB[1] = iB;
                                                scorenowB[2] = jB;


                                                if (scorenowB[0] > prevB[0])
                                                {
                                                    prevB[0] = scorenowB[0];
                                                    prevB[1] = scorenowB[1];
                                                    prevB[2] = scorenowB[2];
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                    copyBoardA[prevB[1], prevB[2]] = 2;
                                    copyBoardA = coloronint(copyBoardA, prevB[1], prevB[2], q, 2);
          //                          turn--;

                                    scorenowA[0] = score(copyBoardA, q);
                                    scorenowA[1] = iA;
                                    scorenowA[2] = jA;

                                    if (scorenowA[0] < prevA[0])
                                    {
                                        prevA[0] = scorenowA[0];
                                        prevA[1] = scorenowA[1];
                                        prevA[2] = scorenowA[2];
                                    }
                                }
                            }
                        }
                        #endregion
                        copyBoard[prevA[1], prevA[2]] = 1;
         //               copyturn++;
                        copyBoard = coloronint(copyBoard, prevA[1], prevA[2], q, 1);
                        //              turn--;
                        //here i check whats the best blue move and do it
                        prevB[0] = -1000000000;
                        prevB[1] = 0;
                        prevB[2] = 0;

                        #region turnB
                        //            turn++;
                        for (int iB = 0; iB < b.GetLength(1); iB++)
                        {
                            for (int jB = 0; jB < b.GetLength(1); jB++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardB[shura, amuda] = copyBoardA[shura, amuda];
                                    }
                                }
                                if (copyBoardB[iB, jB] == 5)
                                {
                                    copyBoardB[iB, jB] = 2;
                                    copyBoardB = coloronint(copyBoardB, iB, jB, q, 2);
                                    // than check best red move and do it

                                    prevC[0] = 1000000000;
                                    prevC[1] = 0;
                                    prevC[2] = 0;

                                    #region turnC
                                    //                                  turn++;
                                    for (int iC = 0; iC < b.GetLength(1); iC++)
                                    {
                                        for (int jC = 0; jC < b.GetLength(1); jC++)
                                        {
                                            for (int shura = 0; shura < b.GetLength(1); shura++)
                                            {
                                                for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                                {
                                                    copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                                }
                                            }
                                            if (copyBoardC[iC, jC] == 5)
                                            {
                                                copyBoardC[iC, jC] = 1;
                                                copyBoardC = coloronint(copyBoardC, iC, jC, q, 1);
                                                scorenowC[0] = score(copyBoardC, q);
                                                scorenowC[1] = iC;
                                                scorenowC[2] = jC;


                                                if (scorenowC[0] < prevC[0])
                                                {
                                                    prevC[0] = scorenowC[0];
                                                    prevC[1] = scorenowC[1];
                                                    prevC[2] = scorenowC[2];
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                    copyBoardB[prevC[1], prevC[2]] = 1;
                                    copyBoardB = coloronint(copyBoardB, prevC[1], prevC[2], q, 1);
                                    //                                     turn--;


                                    scorenowB[0] = score(copyBoardB, q);
                                    scorenowB[1] = iB;
                                    scorenowB[2] = jB;


                                    if (scorenowB[0] > prevB[0])
                                    {
                                        prevB[0] = scorenowB[0];
                                        prevB[1] = scorenowB[1];
                                        prevB[2] = scorenowB[2];
                                    }
                                }
                            }
                        }
                        #endregion
                        copyBoardA[prevB[1], prevB[2]] = 2;
                        copyBoardA = coloronint(copyBoardA, prevB[1], prevB[2], q, 2);
                        //than all blue moves on this board i score and this will be the score
                        prevC[0] = 1000000000;
                        prevC[1] = 0;
                        prevC[2] = 0;

                        #region turnC
                        //                                  turn++;
                        for (int iC = 0; iC < b.GetLength(1); iC++)
                        {
                            for (int jC = 0; jC < b.GetLength(1); jC++)
                            {
                                for (int shura = 0; shura < b.GetLength(1); shura++)
                                {
                                    for (int amuda = 0; amuda < b.GetLength(1); amuda++)
                                    {
                                        copyBoardC[shura, amuda] = copyBoardB[shura, amuda];
                                    }
                                }
                                if (copyBoardC[iC, jC] == 5)
                                {
                                    copyBoardC[iC, jC] = 1;
                                    copyBoardC = coloronint(copyBoardC, iC, jC, q, 1);
                                    scorenowC[0] = score(copyBoardC, q);
                                    scorenowC[1] = iC;
                                    scorenowC[2] = jC;


                                    if (scorenowC[0] < prevC[0])
                                    {
                                        prevC[0] = scorenowC[0];
                                        prevC[1] = scorenowC[1];
                                        prevC[2] = scorenowC[2];
                                    }
                                }
                            }
                        }
                        #endregion
                        copyBoardB[prevC[1], prevC[2]] = 1;
                        copyBoardB = coloronint(copyBoardB, prevC[1], prevC[2], q, 1);

                        scorenow[0] = score(copyBoardB, q);
                        scorenow[1] = i;
                        scorenow[2] = j;

                        if (scorenow[0] > prev[0])
                        {
                            prev[0] = scorenow[0];
                            prev[1] = scorenow[1];
                            prev[2] = scorenow[2];
                        }
                    }
                }
            }

            retArray[0] = prev[1];
            retArray[1] = prev[2];

            return retArray;
        }
        private void playervcomputer(int q, int i, int j,int count)//player move in comp mode
        {
            for (int x = 0; x < q*q; x++)
            {
                for (int y = 0; y < q*q; y++)
                {
                    if (b[x,y].BackColor==Color.Black)
                    {
                        intarray[x, y] = 1;
                    }
                    else if (b[x, y].BackColor == Color.Turquoise)
                    {
                        intarray[x, y] = 2;
                    }
                    else if (b[x, y].BackColor == Color.White)
                    {
                        if (b[x,y].Enabled==true)
                        {
                            intarray[x, y] = 5;
                        }
                        else
                        {
                            intarray[x, y] = 0;
                        }
                    }
                }
            }
            //int count = 0;
            int iai=-1;
            int jai=-1;
            int[] aicoordinates = new int[2];
            int black = 0;
            int torq = 0;
            if (b[i, j].BackColor == Color.White)//ONLY IF ITS WHITE IT IS LEGAL TO PLACE IT
            {
                if (turn % 2 == 0)//CHECKS TURN
                {
                    #region mov1
                    b[i, j].BackColor = Color.Black;
                    intarray[i, j] = 1;//1=black
                    turn++;
                    for (int x = 0; x < (q * q); x++)//MAKES THE WHOLE BOARD DISABLED
                    {
                        for (int y = 0; y < (q * q); y++)
                        {
                            b[x, y].Enabled = false;
                            if (b[x, y].BackColor == Color.White)
                            {
                                intarray[x, y] = 0;
                            }
                        }
                    }
                    int[] isthererezef = rezef(i, j, q, q, intarray);//CHECK TO SEE IF THERES A SEQUENCE IN THE SMALL SQUARE YOU PLACED IN ONE OF ITS COORDINATES
                    if (isthererezef[0] == 1)
                    {
                        for (int y = Math.Abs(j % q - j); y < (Math.Abs(j % q - j) + q); y++)//IF THERE IS A SEQUENCE IT SCANS THE LITTLE BOARD IT IS IN
                        {
                            for (int x = Math.Abs(i % q - i); x < (Math.Abs(i % q - i) + q); x++)
                            {
                                if (turn % 2 == 1)//ACCORDING TO THE TURN, IT COLORS THE BOARD AND CHANGES THE BIG ARRAY VALUE THERE
                                {
                                    b[x, y].BackColor = Color.Black;
                                    intarray[i, j] = 1;
                                    black++;
                                    big[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 1;
                                }
                                else
                                {
                                    b[x, y].BackColor = Color.Turquoise;
                                    intarray[i, j] = 2;
                                    torq++;
                                    big[(Math.Abs(i % q - i)) / q, (Math.Abs(j % q - j)) / q] = 2;
                                }
                            }
                        }
                    }
                    if (torq + black != q * q)//IF THERES STILL ROOM TO PLACE THINGS ON THE LITTLE BOARD IT ENABELS ONLY IT
                    {
                        for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                        {
                            for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                            {
                                b[x, y].Enabled = true;
                                if (b[x, y].BackColor == Color.White)
                                {
                                    intarray[x, y] = 5;
                                }
                            }
                        }
                    }
                    else//IF THERES NO ROOM ON THE LITTLE BOARD IT CHECK 2 THING BEFORE IT CAN ENABLE EVERYTHING
                    {
                        black = 0;
                        torq = 0;
                        for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                        {
                            for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                            {
                                if (intarray[x, y] == 1)//checks if next small board is full
                                {
                                    black++;
                                }
                                else if (intarray[x, y] == 2)
                                {
                                    torq++;
                                }
                            }
                        }
                        if (black + torq == q * q)//IF NEXT SMALL BOARD IS FULL IT ENABLES EVERYTHING
                        {
                            for (int x = 0; x < (q * q); x++)
                            {
                                for (int y = 0; y < (q * q); y++)
                                {
                                    b[x, y].Enabled = true;
                                    if (b[x, y].BackColor == Color.White)
                                    {
                                        intarray[x, y] = 5;
                                    }
                                }
                            }
                        }
                        else//IF NEXT SMALL BOARD ISNT FULL IT ENABLES ONLY IT
                        {
                            for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                            {
                                for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                                {
                                    b[x, y].Enabled = true;
                                    if (b[x, y].BackColor == Color.White)
                                    {
                                        intarray[x, y] = 5;
                                    }
                                }
                            }
                        }
                    }
                    black = 0;
                    torq = 0;
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//IT CHECKS IT IN THE NEXT BOARD IF IT POSSIBLE TO PLACE IN
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)//SCANS IT FOR COLOR COUNT
                        {
                            if (b[x, y].BackColor == Color.Black)
                            {
                                black++;
                            }
                            if (b[x, y].BackColor == Color.Turquoise)
                            {
                                torq++;
                            }
                        }
                    }
                    if (torq + black != q * q)//POSSIBLE TO PLACE IN CUZ THERES ROOM LEFT
                    {
                        for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)//ENABLES ONLT IT
                        {
                            for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)
                            {
                                b[x, y].Enabled = true;
                                if (b[x, y].BackColor == Color.White)
                                {
                                    intarray[x, y] = 5;
                                }
                            }
                        }
                    }
                    else//IF IT IS NOT POSSIBLE TO PLACE IN IT ENABLES EVERYTHING
                    {
                        for (int x = 0; x < (q * q); x++)
                        {
                            for (int y = 0; y < (q * q); y++)
                            {
                                b[x, y].Enabled = true;
                                if (b[x, y].BackColor == Color.White)
                                {
                                    intarray[x, y] = 5;
                                }
                            }
                        }
                    }
                #endregion
                }
                #region wincheck
                torq = 0;
                black = 0;
                for (int x = 0; x < q; x++)//SCANS BIG BOARD AND COUNTS HOW MANY SMALL WINS THERE ARE
                {
                    for (int y = 0; y < q; y++)
                    {
                        if (big[x, y] == 1)
                        {
                            black++;
                        }
                        else if (big[x, y] == 2)
                        {
                            torq++;
                        }
                    }
                }
                if (rezef(iai / q, jai / q, q, q, big)[0] == 1)//CHECKS TO SEE IF THERE IS SEQUENCE ON THE BIG BOARD
                {
                    if (rezef(iai / q, jai / q, q, q, big)[1] == 1)
                    {
                        MessageBox.Show("YOU WIN");//IF SO YOU WIN
                                                   //   pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                    if (rezef(iai / q, jai / q, q, q, big)[1] == 2)
                    {
                        MessageBox.Show("CPU WIN");//IF SO YOU WIN
                                                   //   pictureBox2.Size = panel1.Size; pictureBox2.Visible = true; this.pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
                    }
                }
                else // IF NOT CHECK IF ITS FULL
                {
                    if (black + torq == q * q)//IF ITS FULL BUT NO SEQUENCE, ITS A DRAW
                    {
                        MessageBox.Show("YOU ALL LOST, HAVE FUN IN YOUR PATHETIC LIFE");
                    }
                }
                #endregion
            }
        }
        private int score(int[,] board,int q)
        {
            int[] temp = new int[2];
            int score = 0;
            
            scorevalueplacing(board, scorevalue,q);
            scorevalueplacing(bigA, scorevaluebig,q);
            int full = 0;
            for (int i = 0; i < q*q; i++)
            {
                for (int j = 0; j < q * q; j++)
                {
                    if (board[i, j] == 2|| board[i, j] == 1)
                    {
                        score = score + (scorevalue[i, j] + scorevaluebig[i / q, j / q]*10);
                    }
                    
                    for (int x = (i % q) * q; x < ((i % q) * q) + q; x++)
                    {
                        for (int y = (j % q) * q; y < ((j % q) * q) + q; y++)//checks if a little board is now full
                        {
                            if (board[x, y] == 2)
                            {
                                full++;
                            }
                            if (board[x, y] == 1)
                            {
                                full--;
                            }
                        }
                    }
                    if (full == q * q)// if so adds score
                    {
                        score = score + 20;
                    }
                    if (full == - q * q)
                    {
                        score = score - 20;
                    }
                    
                }
            }
            temp = rezef(1, 1, q, q, bigA);
            if (temp[0] == 1)//CHECKS TO SEE IF THERE IS SEQUENCE ON THE BIG BOARD
            {
                if (temp[1] == 2)
                {
                    score = score + 20000000;
                }
                if (temp[1] == 1)
                {
                    score = score - 20000000;
                }
            }
            return score;
        }
        private void button1_Click(object sender, EventArgs e)//creates board and initial scorevalue
        {
            panel1.Controls.Clear();
            int q;
            if (textBox1.Text == "")
            {
                q = 3;
            }
            else
            {
                q = int.Parse(textBox1.Text);
            }
            b = new Button[q * q, q * q];
            big = new int[q, q];
            bigA = new int[q, q];
            intarray = new int[q * q, q * q];
            scorevalue = new int[q * q, q * q];
            scorevaluebig = new int[q, q];
            #region makeboard
            for (int i = 0; i < q * q; i++)
            {
                for (int j = 0; j < q * q; j++)
                {
                    b[i, j] = new Button();
                    b[i, j].Size = new Size(panel1.Width / ((q * q) + (q - 1)), panel1.Height / ((q * q) + (q - 1)));
                    b[i, j].Location = new Point(i % q * b[i, j].Width + i / q * b[i, j].Width * q + i / q * b[i, j].Width, j % q * b[i, j].Height + j / q * b[i, j].Height * q + j / q * b[i, j].Height);
                    panel1.Controls.Add(b[i, j]);
                    b[i, j].Click += Form1_Click;
                    b[i, j].BackColor = Color.White;
                    intarray[i, j] = 0;
                    big[i / q, j / q] = 0;
                    int n = ((j * b.GetLength(1)) + i);
                    b[i, j].Tag = n.ToString();
                }
            }
            #endregion
            #region scorevalue
            //for (int i = 0; i < q; i++)
            //    {
            //        for (int j = 0; j < q; j++)
            //        {
            //            if (i == j)
            //            {
            //                scorevalue[i, j] = 3;
            //              //  scorevaluebig[i/q, j/q] = 3;
            //            }
            //            else
            //            {
            //                scorevalue[i, j] = 2;
            //           //     scorevaluebig[i/q, j/q] = 2;
            //            }
            //            if (i==(q-i)+1)
            //            {
            //                scorevalue[i, j] = 4;
            //            //    scorevaluebig[i/q, j/q] = 4;
            //            }
            //        }
            //    }
            #endregion
        }
        void Form1_Click(object sender, EventArgs e)
        {
            if (turn%2==1)
            {
                label1.Text = ("Black's turn");
            }
            else
            {
                label1.Text = ("Blue's turn");
            }
            int q;
            if (textBox1.Text == "")
            {
                q = 3;
            }
            else
            {
                q = int.Parse(textBox1.Text);
            }
            string s = (((Button)(sender)).Tag).ToString();
            int n = int.Parse(s);
            int i = n % b.GetLength(1);// i,j are the coordinates for the button i clicked on now
            int j = n / b.GetLength(1);
            if (mode == 2)
            {
                playervplayer(q, i, j);
            }
            else if (mode==1)
            {
                count = 0;
                playervcomputer(q, i, j,count);
            }
            else if (mode==0)
            {
                MessageBox.Show("select something");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (mode == 0)
            {
                mode = 2;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (mode == 0)
            {
                mode = 1;
            }
        }
        private void aimove (int sent,int iai, int jai)
        {
            if (textBox1.Text == "")
            {
                q = 3;
            }
            else
            {
                q = int.Parse(textBox1.Text);
            }
            int[] aicoordinates = new int[2];
            int black = 0;
            int torq = 0;
            if (turn % 2 == 1)
            {
          //      int alpha = 0;
          //      int beta = 10000000;
                int[] prev = new int[3];
                int[] current = new int[3];
                if (sent==0)
                {
                    aicoordinates = whatmovesarethere(intarray, q, count, 1);//1 instead of turn
                    iai = aicoordinates[0];
                    jai = aicoordinates[1];
                }

                if (iai != -1 && b[iai, jai].BackColor == Color.White && b[iai, jai].Enabled == true)
                {
                    #region mov2
                    b[iai, jai].BackColor = Color.Turquoise;
                    intarray[iai, jai] = 2;//2=blue
                    turn++;
                    for (int x = 0; x < (q * q); x++)//MAKES THE WHOLE BOARD DISABLED
                    {
                        for (int y = 0; y < (q * q); y++)
                        {
                            b[x, y].Enabled = false;
                        }
                    }
                    int[] isthererezef = rezef(iai, jai, q, q, intarray);//CHECK TO SEE IF THERES A SEQUENCE IN THE SMALL SQUARE YOU PLACED IN ONE OF ITS COORDINATES
                    if (isthererezef[0] == 1)
                    {
                        for (int y = Math.Abs(jai % q - jai); y < (Math.Abs(jai % q - jai) + q); y++)//IF THERE IS A SEQUENCE IT SCANS THE LITTLE BOARD IT IS IN
                        {
                            for (int x = Math.Abs(iai % q - iai); x < (Math.Abs(iai % q - iai) + q); x++)
                            {
                                if (turn % 2 == 1)//ACCORDING TO THE TURN, IT COLORS THE BOARD AND CHANGES THE BIG ARRAY VALUE THERE
                                {
                                    b[x, y].BackColor = Color.Black;
                                    intarray[iai, jai] = 1;
                                    black++;
                                    big[(Math.Abs(iai % q - iai)) / q, (Math.Abs(jai % q - jai)) / q] = 1;
                                }
                                else
                                {
                                    b[x, y].BackColor = Color.Turquoise;
                                    intarray[iai, jai] = 2;
                                    torq++;
                                    big[(Math.Abs(iai % q - iai)) / q, (Math.Abs(jai % q - jai)) / q] = 2;
                                }
                            }
                        }
                    }
                    if (torq + black != q * q)//IF THERES STILL ROOM TO PLACE THINGS ON THE LITTLE BOARD IT ENABELS ONLY IT
                    {
                        for (int x = (iai % q) * q; x < ((iai % q) * q) + q; x++)
                        {
                            for (int y = (jai % q) * q; y < ((jai % q) * q) + q; y++)
                            {
                                b[x, y].Enabled = true;
                            }
                        }
                    }
                    else//IF THERES NO ROOM ON THE LITTLE BOARD IT CHECK 2 THING BEFORE IT CAN ENABLE EVERYTHING
                    {
                        black = 0;
                        torq = 0;
                        for (int x = (iai % q) * q; x < ((iai % q) * q) + q; x++)
                        {
                            for (int y = (jai % q) * q; y < ((jai % q) * q) + q; y++)
                            {
                                if (intarray[x, y] == 1)//checks if next small board is full
                                {
                                    black++;
                                }
                                else if (intarray[x, y] == 2)
                                {
                                    torq++;
                                }
                            }
                        }
                        if (black + torq == q * q)//IF NEXT SMALL BOARD IS FULL IT ENABLES EVERYTHING
                        {
                            for (int x = 0; x < (q * q); x++)
                            {
                                for (int y = 0; y < (q * q); y++)
                                {
                                    b[x, y].Enabled = true;
                                }
                            }
                        }
                        else//IF NEXT SMALL BOARD ISNT FULL IT ENABLES ONLY IT
                        {
                            for (int x = (iai % q) * q; x < ((iai % q) * q) + q; x++)
                            {
                                for (int y = (jai % q) * q; y < ((jai % q) * q) + q; y++)
                                {
                                    b[x, y].Enabled = true;
                                }
                            }
                        }
                    }
                    black = 0;
                    torq = 0;
                    for (int x = (iai % q) * q; x < ((iai % q) * q) + q; x++)//IT CHECKS IT IN THE NEXT BOARD IF IT POSSIBLE TO PLACE IN
                    {
                        for (int y = (jai % q) * q; y < ((jai % q) * q) + q; y++)//SCANS IT FOR COLOR COUNT
                        {
                            if (b[x, y].BackColor == Color.Black)
                            {
                                black++;
                            }
                            if (b[x, y].BackColor == Color.Turquoise)
                            {
                                torq++;
                            }
                        }
                    }
                    if (torq + black != q * q)//POSSIBLE TO PLACE IN CUZ THERES ROOM LEFT
                    {
                        for (int x = (iai % q) * q; x < ((iai % q) * q) + q; x++)//ENABLES ONLT IT
                        {
                            for (int y = (jai % q) * q; y < ((jai % q) * q) + q; y++)
                            {
                                b[x, y].Enabled = true;
                            }
                        }
                    }
                    else//IF IT IS NOT POSSIBLE TO PLACE IN IT ENABLES EVERYTHING
                    {
                        for (int x = 0; x < (q * q); x++)
                        {
                            for (int y = 0; y < (q * q); y++)
                            {
                                b[x, y].Enabled = true;
                            }
                        }
                    }
                    #endregion
                }
            }
            #region wincheck
            torq = 0;
            black = 0;
            for (int x = 0; x < q; x++)//SCANS BIG BOARD AND COUNTS HOW MANY SMALL WINS THERE ARE
            {
                for (int y = 0; y < q; y++)
                {
                    if (big[x, y] == 1)
                    {
                        black++;
                    }
                    else if (big[x, y] == 2)
                    {
                        torq++;
                    }
                }
            }
            if (rezef(iai / q, jai / q, q, q, big)[0] == 1)//CHECKS TO SEE IF THERE IS SEQUENCE ON THE BIG BOARD
            {
                if (rezef(iai / q, jai / q, q, q, big)[1] == 1)
                {
                    MessageBox.Show("YOU WIN");//IF SO YOU WIN
                                               //   pictureBox1.Size = panel1.Size; pictureBox1.Visible = true; this.pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                if (rezef(iai / q, jai / q, q, q, big)[1] == 2)
                {
                    MessageBox.Show("CPU WIN");//IF SO YOU WIN
                                               //   pictureBox2.Size = panel1.Size; pictureBox2.Visible = true; this.pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
                }
            }
            else // IF NOT CHECK IF ITS FULL
            {
                if (black + torq == q * q)//IF ITS FULL BUT NO SEQUENCE, ITS A DRAW
                {
                    MessageBox.Show("TIED");
                }
            }
            #endregion
        }
        private void button4_Click(object sender, EventArgs e)//ai plays
        {
            if (turn % 2 == 1)
            {
                label1.Text = ("Black's turn");
            }
            else
            {
                label1.Text = ("Blue's turn");
            }
            aimove(0,-1,-1);

        }
    }
}
//absolute value gets you to beginning of current board
//i%q * q is next board