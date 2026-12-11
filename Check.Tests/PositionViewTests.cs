using System.Linq;
using Check.Models;
using Check.ViewModels;
using Check.Views;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Check.Tests.TestHelpers;

namespace Check.Tests
{
    // Undo and redo as the user sees it. WPF controls are involved, so everything runs on an STA thread.

    [TestClass]
    public class PositionViewTests
    {
        [TestMethod]
        public void Move_CanBeUndoneAndRedone()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.MoveRandom();

                byte[] afterMove = Fields(viewModel);

                CollectionAssert.AreNotEqual(start, afterMove);
                Assert.IsTrue(view.CanUndo);
                Assert.IsFalse(view.CanRedo);

                view.UndoLastAction();

                CollectionAssert.AreEqual(start, Fields(viewModel));
                Assert.IsTrue(view.CanRedo);

                view.RedoLastAction();

                CollectionAssert.AreEqual(afterMove, Fields(viewModel));
            } );
        }

        [TestMethod]
        public void NewAction_ClearsTheRedoStack()
        {
            RunSta(() =>
            {
                (PositionView view, _) = NewView();

                view.MoveRandom();
                view.UndoLastAction();

                Assert.IsTrue(view.CanRedo);

                view.MoveRandom();

                Assert.IsFalse(view.CanRedo);
            } );
        }

        [TestMethod]
        public void UndoToStartPosition_LeavesLegalMoves()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                view.MoveRandom();

                byte[] afterMove = Fields(viewModel);

                view.ToStartPosition();
                view.UndoLastAction();

                CollectionAssert.AreEqual(afterMove, Fields(viewModel));
                Assert.IsTrue(viewModel.Position.PossibleMoves.Any(), "After undo the restored position needs its moves");
            } );
        }

        [TestMethod]
        public void ToSpecialPosition_CanBeUndoneAndRedone()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.ToSpecialPosition();

                byte[] special = Fields(viewModel);

                CollectionAssert.AreNotEqual(start, special);

                view.UndoLastAction();
                CollectionAssert.AreEqual(start, Fields(viewModel));

                view.RedoLastAction();
                CollectionAssert.AreEqual(special, Fields(viewModel));

                view.UndoLastAction();
                view.RedoLastAction();
                CollectionAssert.AreEqual(special, Fields(viewModel), "Repeating undo and redo must keep working");
            } );
        }

        [TestMethod]
        public void ClearBoard_CanBeUndoneAndRedone()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.ClearBoard();

                Assert.AreEqual(0, PieceCount(viewModel));

                view.UndoLastAction();
                CollectionAssert.AreEqual(start, Fields(viewModel));

                view.RedoLastAction();
                Assert.AreEqual(0, PieceCount(viewModel));
            } );
        }

        [TestMethod]
        public void FlipTurn_CanBeUndone()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                view.FlipTurn();

                Assert.AreEqual((byte) Position.TurnEnum.Black, Fields(viewModel)[0]);

                view.UndoLastAction();

                Assert.AreEqual((byte) Position.TurnEnum.White, Fields(viewModel)[0]);
            } );
        }

        [TestMethod]
        public void SwitchingBetweenPlayingAndEditing_CanBeUndoneAndRedone()
        {
            RunSta(() =>
            {
                (PositionView view, _) = NewView();

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);

                Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus);
                Assert.IsTrue(view.CanUndo);

                view.UndoLastAction();
                Assert.AreEqual(PositionView.OperationStatusEnum.Playing, view.OperationStatus);

                view.RedoLastAction();
                Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus);
            } );
        }

        [TestMethod]
        public void SwitchingToTheCurrentMode_IsNotAnAction()
        {
            RunSta(() =>
            {
                (PositionView view, _) = NewView();

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Playing);

                Assert.IsFalse(view.CanUndo);
            } );
        }

        [TestMethod]
        public void OperationStatusChanged_IsRaisedByUndo()
        {
            RunSta(() =>
            {
                (PositionView view, _) = NewView();

                int raised = 0;

                view.OperationStatusChanged += () => raised += 1;

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                view.UndoLastAction();

                Assert.AreEqual(2, raised);
            } );
        }

        [TestMethod]
        public void UndoWhileEditing_Works()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                view.ClearBoard();

                Assert.AreEqual(0, PieceCount(viewModel));

                view.UndoLastAction();

                CollectionAssert.AreEqual(start, Fields(viewModel));
                Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus, "Undoing an edit must not leave edit mode");

                view.UndoLastAction();

                Assert.AreEqual(PositionView.OperationStatusEnum.Playing, view.OperationStatus);
            } );
        }

        [TestMethod]
        public void StartAndSpecialPosition_WorkWhileEditing_AndCanBeUndone()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                view.ClearBoard();
                view.ToSpecialPosition();

                CollectionAssert.AreEqual(new Position(false).CopyFields(), Fields(viewModel));

                view.ToStartPosition();

                CollectionAssert.AreEqual(start, Fields(viewModel));
                Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus);

                view.UndoLastAction();

                CollectionAssert.AreEqual(new Position(false).CopyFields(), Fields(viewModel));
                Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus);
            } );
        }

        [TestMethod]
        public void SavePosition_WorksWhileEditing()
        {
            RunSta(() =>
            {
                string directory = System.IO.Path.Combine(System.IO.Path.GetTempPath(), System.Guid.NewGuid().ToString("N"));
                string previous  = System.IO.Directory.GetCurrentDirectory();

                System.IO.Directory.CreateDirectory(directory);

                try
                {
                    // SavePosition uses the default file name, in the current directory

                    System.IO.Directory.SetCurrentDirectory(directory);

                    (PositionView view, PositionViewModel viewModel) = NewView();

                    view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                    view.ClearBoard();
                    view.SavePosition();

                    Assert.IsTrue(System.IO.File.Exists("default.pos"));

                    view.ToStartPosition();
                    view.LoadPosition();

                    Assert.AreEqual(0, PieceCount(viewModel), "Load restores the saved, empty board");
                    Assert.AreEqual(PositionView.OperationStatusEnum.Editing, view.OperationStatus);
                }
                finally
                {
                    System.IO.Directory.SetCurrentDirectory(previous);
                    System.IO.Directory.Delete(directory, true);
                }
            } );
        }

        [TestMethod]
        public void SwitchingToPlaying_RecordsTheEditedPosition()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                view.ClearBoard();
                view.SwitchOperationStatus(PositionView.OperationStatusEnum.Playing);

                Assert.IsTrue(viewModel.Positions.ContainsKey(viewModel.Position.CopyFields()));
            } );
        }

        [TestMethod]
        public void UndoAll_ThenRedoAll_ReturnsToTheSamePosition()
        {
            RunSta(() =>
            {
                (PositionView view, PositionViewModel viewModel) = NewView();

                byte[] start = Fields(viewModel);

                view.MoveRandom();
                view.MoveRandom();
                view.FlipTurn();
                view.MoveRandom();

                byte[] end = Fields(viewModel);

                while (view.CanUndo) view.UndoLastAction();

                CollectionAssert.AreEqual(start, Fields(viewModel));

                while (view.CanRedo) view.RedoLastAction();

                CollectionAssert.AreEqual(end, Fields(viewModel));
            } );
        }
    }
}
