using System.Linq;
using Check.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Check.Tests.TestHelpers;

namespace Check.Tests
{
    [TestClass]
    public class PositionTests
    {
        // Number of legal move sequences from the start position of international draughts.
        // These are well known numbers, so they test the whole move and take generator.

        private static long Perft(Position position, int depth)
        {
            position.GetMovesAndTakes();

            Move[] moves = position.PossibleMoves.Select(move => move.Copy()).ToArray();

            if (depth == 1) return moves.Length;

            long result = 0;

            foreach (Move move in moves)
            {
                Move m = move;

                position.MoveInSitu(ref m);

                result += Perft(position, depth - 1);

                position.UndoMoveInSitu(ref m);
            }

            return result;
        }

        [TestMethod]
        [DataRow(1,      9L)]
        [DataRow(2,     81L)]
        [DataRow(3,    658L)]
        [DataRow(4,   4265L)]
        [DataRow(5,  27117L)]
        [DataRow(6, 167140L)]
        public void Perft_FromStartPosition_MatchesKnownNumbers(int depth, long expected)
        {
            Assert.AreEqual(expected, Perft(new Position(), depth));
        }

        [TestMethod]
        public void StartPosition_HasTwentyPiecesPerSide_AndWhiteToMove()
        {
            Position position = new Position();

            byte[] fields = position.CopyFields();

            Assert.AreEqual(20, fields.Count(field => field == (byte) Field.FieldContentEnum.WhiteMan));
            Assert.AreEqual(20, fields.Count(field => field == (byte) Field.FieldContentEnum.BlackMan));
            Assert.AreEqual((byte) Position.TurnEnum.White, fields[0]);
        }

        [TestMethod]
        public void Man_MovesOnlyForward()
        {
            Position position = Build(Position.TurnEnum.White, (33, WM), (1, BM));

            CollectionAssert.AreEquivalent(new[] { 28, 29 }, Moves(position).Select(move => move.ToField).ToArray());
            Assert.IsTrue(Moves(position).All(move => ! move.IsTake));
        }

        [TestMethod]
        public void Man_TakesBackwards()
        {
            // The white man on 28 has to take the black man on 33 and land on 39

            Position position = Build(Position.TurnEnum.White, (28, WM), (33, BM));

            Move[] moves = Moves(position);

            Assert.AreEqual(1, moves.Length);
            Assert.AreEqual(28, moves[0].FromField);
            Assert.AreEqual(39, moves[0].ToField);
            CollectionAssert.AreEqual(new[] { 33 }, moves[0].TakeFields);
        }

        [TestMethod]
        public void Taking_IsMandatory()
        {
            Position position = Build(Position.TurnEnum.White, (28, WM), (22, BM), (40, WM));

            Assert.IsTrue(Moves(position).All(move => move.IsTake));
        }

        [TestMethod]
        public void MajorityRule_OnlyTheLongestTakeCanBePlayed()
        {
            // 28 can take one piece (22), 39 can take two (34 and 24)

            Position position = Build(Position.TurnEnum.White, (28, WM), (22, BM), (39, WM), (34, BM), (24, BM));

            Move[] moves = Moves(position);

            Assert.AreEqual(1, moves.Length);
            Assert.AreEqual(39, moves[0].FromField);
            Assert.AreEqual(19, moves[0].ToField);
            CollectionAssert.AreEquivalent(new[] { 34, 24 }, moves[0].TakeFields);
        }

        [TestMethod]
        public void King_MovesAlongTheWholeDiagonal()
        {
            // 46 is on the edge, on the long diagonal 46 - 5

            Position position = Build(Position.TurnEnum.White, (46, WK), (1, BM));

            CollectionAssert.AreEquivalent(new[] { 41, 37, 32, 28, 23, 19, 14, 10, 5 }, Moves(position).Select(move => move.ToField).ToArray());
        }

        [TestMethod]
        public void King_CanLandOnAnyEmptyFieldBehindTheTakenPiece()
        {
            Position position = Build(Position.TurnEnum.White, (46, WK), (28, BM));

            Move[] moves = Moves(position);

            CollectionAssert.AreEquivalent(new[] { 23, 19, 14, 10, 5 }, moves.Select(move => move.ToField).ToArray());
            Assert.IsTrue(moves.All(move => move.FromField == 46));
            Assert.IsTrue(moves.All(move => move.TakeFields.SequenceEqual(new[] { 28 })));
        }

        [TestMethod]
        public void King_CannotJumpOverTwoPiecesInARow()
        {
            Position position = Build(Position.TurnEnum.White, (46, WK), (37, BM), (32, BM), (1, BM));

            Assert.IsTrue(Moves(position).All(move => ! move.IsTake));
            CollectionAssert.AreEquivalent(new[] { 41 }, Moves(position).Select(move => move.ToField).ToArray());
        }

        [TestMethod]
        public void Move_ChangesTurn_AndUndoRestoresEverything()
        {
            Position position = new Position();

            byte[] before = position.CopyFields();

            Move move = Moves(position).First();

            position.MoveInSitu(ref move);

            Assert.AreEqual((byte) Position.TurnEnum.Black, position.CopyFields()[0]);
            Assert.IsFalse(position.FieldsEqual(before));

            position.UndoMoveInSitu(ref move);

            Assert.IsTrue(position.FieldsEqual(before));
        }

        [TestMethod]
        public void Take_RemovesPieces_AndUndoRestoresThem()
        {
            Position position = Build(Position.TurnEnum.White, (39, WM), (34, BM), (24, BM), (1, BM));

            byte[] before = position.CopyFields();

            Move move = Moves(position).Single();

            position.MoveInSitu(ref move);

            byte[] after = position.CopyFields();

            Assert.AreEqual((byte) Field.FieldContentEnum.Empty, after[34]);
            Assert.AreEqual((byte) Field.FieldContentEnum.Empty, after[24]);
            Assert.AreEqual((byte) Field.FieldContentEnum.WhiteMan, after[19]);

            position.UndoMoveInSitu(ref move);

            Assert.IsTrue(position.FieldsEqual(before));
        }

        [TestMethod]
        public void Man_ReachingTheLastRow_BecomesKing_AndUndoMakesItAManAgain()
        {
            Position position = Build(Position.TurnEnum.White, (6, WM), (50, BM));

            byte[] before = position.CopyFields();

            Move move = Moves(position).Single();

            position.MoveInSitu(ref move);

            Assert.IsTrue(move.Promoted);
            Assert.AreEqual((byte) Field.FieldContentEnum.WhiteKing, position.CopyFields()[1]);

            position.UndoMoveInSitu(ref move);

            Assert.IsFalse(move.Promoted);
            Assert.IsTrue(position.FieldsEqual(before));
        }

        [TestMethod]
        public void Black_PromotesOnTheBottomRow()
        {
            Position position = Build(Position.TurnEnum.Black, (41, BM), (1, WM));

            Move move = Moves(position).First(m => m.ToField == 46);

            position.MoveInSitu(ref move);

            Assert.AreEqual((byte) Field.FieldContentEnum.BlackKing, position.CopyFields()[46]);
        }

        [TestMethod]
        public void Copy_IsIndependentOfTheOriginal()
        {
            Position position = new Position();
            Position copy     = position.Copy();

            Assert.IsTrue(position.Equals(copy));

            Move move = Moves(position).First();

            position.MoveInSitu(ref move);

            Assert.IsFalse(position.Equals(copy));
        }

        [TestMethod]
        public void Equals_TakesTheTurnIntoAccount()
        {
            Position white = Build(Position.TurnEnum.White, (33, WM), (1, BM));
            Position black = Build(Position.TurnEnum.Black, (33, WM), (1, BM));

            Assert.IsFalse(white.Equals(black));
        }

        [TestMethod]
        public void SaveAndLoad_RoundTrips()
        {
            string file = System.IO.Path.GetTempFileName();

            try
            {
                Position saved = Build(Position.TurnEnum.Black, (17, WK), (30, BM), (45, BK));

                saved.Save(file);

                Position loaded = new Position();

                Assert.IsTrue(loaded.Load(file));
                Assert.IsTrue(saved.Equals(loaded));
            }
            finally
            {
                System.IO.File.Delete(file);
            }
        }

        [TestMethod]
        public void Clear_RemovesAllPieces()
        {
            Position position = new Position();

            position.Clear();
            position.GetMovesAndTakes();

            Assert.AreEqual(0, position.NumberOfMoves);
        }
    }
}
