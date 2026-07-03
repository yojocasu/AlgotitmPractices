using Xunit;
using Practica.Test;

namespace Practica.Tests
{
    public class SquareImagesTests
    {
        [Fact]
        public void NoZeros_Returns_Defaults()
        {
            int[][] image = new int[][]
            {
                new int[] { 1, 1, 1 },
                new int[] { 1, 1, 1 },
                new int[] { 1, 1, 1 }
            };

            var result = SquareImages.getSquareImage(image);

            Assert.Equal(-1, result.row);
            Assert.Equal(-1, result.column);
            Assert.Equal(0, result.width);
            Assert.Equal(0, result.height);
        }

        [Fact]
        public void SingleZero_Returns_CorrectPositionAndSize()
        {
            int[][] image = new int[][]
            {
                new int[] { 1, 1, 1 },
                new int[] { 1, 0, 1 },
                new int[] { 1, 1, 1 }
            };

            var result = SquareImages.getSquareImage(image);

            Assert.Equal(1, result.row);
            Assert.Equal(1, result.column);
            Assert.Equal(1, result.width);
            Assert.Equal(1, result.height);
        }

        [Fact]
        public void SquareBlock2x2_TopLeft_Returns_2x2()
        {
            int[][] image = new int[][]
            {
                new int[] { 0, 0, 1 },
                new int[] { 0, 0, 1 },
                new int[] { 1, 1, 1 }
            };

            var result = SquareImages.getSquareImage(image);

            Assert.Equal(0, result.row);
            Assert.Equal(0, result.column);
            Assert.Equal(2, result.width);
            Assert.Equal(2, result.height);
        }

        [Fact]
        public void Rectangle3x2_Offset_Returns_CorrectBounds()
        {
            int[][] image = new int[][]
            {
                new int[] { 1, 1, 1, 1, 1 },
                new int[] { 1, 1, 0, 0, 1 },
                new int[] { 1, 1, 0, 0, 1 },
                new int[] { 1, 1, 0, 0, 1 },
                new int[] { 1, 1, 1, 1, 1 }
            };

            var result = SquareImages.getSquareImage(image);

            Assert.Equal(1, result.row);
            Assert.Equal(2, result.column);
            Assert.Equal(2, result.width);
            Assert.Equal(3, result.height);
        }

        [Fact]
        public void NonContiguousZeros_FirstRowDeterminesWidth()
        {
            // First row with zeros has two zero cells (columns 1 and 3).
            // Algorithm counts zeros in that first row to determine width,
            // and counts any row containing zeros to determine height.
            int[][] image = new int[][]
            {
                new int[] { 1, 1, 1, 1, 1 },
                new int[] { 1, 0, 1, 0, 1 }, // first zero row -> width should be 2, column should be first zero column = 1
                new int[] { 1, 0, 1, 1, 1 }, // another row with a zero -> increases height
                new int[] { 1, 1, 1, 1, 1 }
            };

            var result = SquareImages.getSquareImage(image);

            Assert.Equal(1, result.row);
            Assert.Equal(1, result.column);
            Assert.Equal(2, result.width); // counted from first zero row (two zeros)
            Assert.Equal(2, result.height); // two rows contain at least one zero
        }
    }
}