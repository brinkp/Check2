using System.Linq;
using Check.Models;
using Check.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Check.Tests.TestHelpers;

namespace Check.Tests
{
    [TestClass]
    public class ViewModelTests
    {
        #region ByteArrayComparer

        [TestMethod]
        public void ByteArrayComparer_EqualContent_GivesEqualHashCodes()
        {
            BaseViewModel.ByteArrayComparer comparer = new BaseViewModel.ByteArrayComparer();

            byte[] a = { 1, 2, 3 };
            byte[] b = { 1, 2, 3 };

            Assert.IsTrue(comparer.Equals(a, b));
            Assert.AreEqual(comparer.GetHashCode(a), comparer.GetHashCode(b));
        }

        [TestMethod]
        public void ByteArrayComparer_DifferentContent_IsNotEqual()
        {
            BaseViewModel.ByteArrayComparer comparer = new BaseViewModel.ByteArrayComparer();

            Assert.IsFalse(comparer.Equals(new byte[] { 1, 2, 3 }, new byte[] { 1, 2, 4 }));
            Assert.IsFalse(comparer.Equals(new byte[] { 1, 2, 3 }, new byte[] { 1, 2 }));
            Assert.IsFalse(comparer.Equals(null, new byte[] { 1 }));
        }

        [TestMethod]
        public void ByteArrayComparer_WorksAsDictionaryComparer()
        {
            var dictionary = new System.Collections.Generic.Dictionary<byte[], int>(new BaseViewModel.ByteArrayComparer()) { { new byte[] { 1, 2, 3 }, 7 } };

            Assert.IsTrue(dictionary.TryGetValue(new byte[] { 1, 2, 3 }, out int value));
            Assert.AreEqual(7, value);
        }

        #endregion

        #region Positions

        [TestMethod]
        public void Positions_ContainsTheStartPosition()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            Assert.AreEqual(1, viewModel.Positions.Count);
            Assert.IsTrue(viewModel.Positions.ContainsKey(new Position().CopyFields()));
        }

        [TestMethod]
        public void Move_ReplacesThePosition_AndRecordsIt()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            Position first = viewModel.Position;
            Move     move  = first.PossibleMoves.First();

            viewModel.Move(ref move);

            Assert.AreNotSame(first, viewModel.Position);
            Assert.AreEqual(2, viewModel.Positions.Count);
            Assert.IsTrue(viewModel.Positions.ContainsKey(viewModel.Position.CopyFields()));
        }

        [TestMethod]
        public void Positions_AreNotChangedByLaterChangesInSitu()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            byte[] startFields = viewModel.Position.CopyFields();

            Move move = viewModel.Position.PossibleMoves.First();

            viewModel.Position.MoveInSitu(ref move);

            Assert.IsTrue(viewModel.Positions.ContainsKey(startFields), "The recorded start position must not follow the live position");
            Assert.IsFalse(viewModel.Positions.ContainsKey(viewModel.Position.CopyFields()));
        }

        [TestMethod]
        public void RecordPosition_DoesNotRecordTheSamePositionTwice()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            viewModel.RecordPosition();
            viewModel.RecordPosition();

            Assert.AreEqual(1, viewModel.Positions.Count);
        }

        #endregion

        #region Playing

        [TestMethod]
        public void MoveRandom_PlaysALegalMove()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            Move move = viewModel.MoveRandom();

            Assert.IsTrue(move.IsValid);
            Assert.AreEqual((byte) Position.TurnEnum.Black, viewModel.Position.CopyFields()[0]);
        }

        [TestMethod]
        public void PlayRandom_PlaysUntilTheGameIsOver()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            viewModel.PlayRandom(null).GetAwaiter().GetResult();

            Assert.AreEqual(0, viewModel.Position.NumberOfMoves);
        }

        #endregion

        #region SolveCombination

        [TestMethod]
        public void SolveCombination_FindsTheWinningMove_WhenTheOpponentHasNoMovesLeft()
        {
            // Taking the black man on 22 leaves black without pieces

            PositionViewModel viewModel = new PositionViewModel(Build(Position.TurnEnum.White, (28, WM), (22, BM)));

            Move move = viewModel.SolveCombination(null).GetAwaiter().GetResult();

            Assert.IsTrue(move.IsValid);
            Assert.AreEqual(28, move.FromField);
            Assert.AreEqual(17, move.ToField);
        }

        [TestMethod]
        public void SolveCombination_ReturnsNoMove_WhenThereIsNoCombination()
        {
            PositionViewModel viewModel = new PositionViewModel(Build(Position.TurnEnum.White, (33, WM), (18, BM)));

            Move move = viewModel.SolveCombination(null).GetAwaiter().GetResult();

            Assert.IsFalse(move.IsValid);
        }

        [TestMethod]
        public void SolveCombination_OnTheSpecialPosition_FindsALegalMove_AndLeavesThePositionUnchanged()
        {
            // This position used to crash the solver: an item with the same key had already been added

            PositionViewModel viewModel = new PositionViewModel(new Position(false));

            byte[] before = viewModel.Position.CopyFields();

            Move move = viewModel.SolveCombination(null).GetAwaiter().GetResult();

            Assert.IsTrue(move.IsValid);
            Assert.IsTrue(viewModel.Position.FieldsEqual(before));
            Assert.IsTrue(new Position(false).PossibleMoves.Any(m => (m.FromField == move.FromField) && (m.ToField == move.ToField)));
        }

        #endregion

        #region FieldViewModel

        [TestMethod]
        public void FieldViewModel_FollowsThePositionWhenItIsReplaced()
        {
            PositionViewModel viewModel = new PositionViewModel(new Position());

            FieldViewModel[] fields = Enumerable.Range(1, 50).Select(index => new FieldViewModel(viewModel, index)).ToArray();

            Move move = viewModel.Position.PossibleMoves.First();

            viewModel.Move(ref move);

            Assert.AreEqual(Field.FieldContentEnum.Empty   , fields[move.FromField - 1].FieldContent);
            Assert.AreEqual(Field.FieldContentEnum.WhiteMan, fields[move.ToField   - 1].FieldContent);
        }

        #endregion
    }
}
