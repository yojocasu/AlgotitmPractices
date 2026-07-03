using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
namespace Practica.Test
{
    public class SquareImages
    {
        public record dataImage( int row, int column, int width, int height, string SquateText = "Square");
        public static dataImage getSquareImage(int[][] imageNumber)
        {
            int row = -1, column = -1, width = 0, height = 0, rGap = 0;
            bool isSquare = true, isFirstRow = true;

            for (int i = 0; i < imageNumber.Length; i++)
            {
                var r = imageNumber[i];
                if (r.ToList().Any(a => a == 0))
                {
                    height++;
                    if (rGap == 1)
                    {
                        isSquare = false;
                        break;
                    }

                    int tempColumn = -1, tempWidth = 0, gap = 0;
                    for (int j = 0; j < r.Length; j++)
                    {
                        if (r[j] == 0)
                        {
                            if (tempColumn == -1) tempColumn = j;
                            if (gap != 1) tempWidth++;
                        }
                        else
                        {
                            if (tempWidth > 0) gap = 1;
                        }
                    }

                    if (isFirstRow)
                    {
                        column = tempColumn;
                        width = tempWidth;
                        isFirstRow = !isFirstRow;
                        row = i;
                    }
                    else
                    {
                        if (column != tempColumn || width != tempWidth) isSquare = false;
                    }

                }
                else
                {
                    if (height > 0) rGap = 1;
                }
            }

            if (!isSquare)
                return new dataImage(0, 0, 0, 0, "Not Square");

            return new dataImage(row, column, width, height, "Not Square");

        }
    }
}
