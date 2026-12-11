using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using Check.Models;
using Check.ViewModels;
using Check.Views;

namespace Check.Tests
{
    internal static class TestHelpers
    {
        // A position with only the given pieces on the board. Field 0 holds whose turn it is.

        public static Position Build(Position.TurnEnum turn, params (int field, Field.FieldContentEnum content)[] pieces)
        {
            byte[] fields = new byte[51];

            fields[0] = (byte) turn;

            foreach ((int field, Field.FieldContentEnum content) in pieces)
            {
                fields[field] = (byte) content;
            }

            Position position = new Position(fields);

            position.GetMovesAndTakes();

            return position;
        }

        public const Field.FieldContentEnum WM = Field.FieldContentEnum.WhiteMan ;
        public const Field.FieldContentEnum BM = Field.FieldContentEnum.BlackMan ;
        public const Field.FieldContentEnum WK = Field.FieldContentEnum.WhiteKing;
        public const Field.FieldContentEnum BK = Field.FieldContentEnum.BlackKing;

        public static Move[] Moves(Position position) => position.PossibleMoves.ToArray();

        public static byte[] Fields(PositionViewModel viewModel) => viewModel.Position.CopyFields();

        public static int PieceCount(PositionViewModel viewModel) => viewModel.Position.CopyFields().Skip(1).Count(field => field != (byte) Field.FieldContentEnum.Empty);

        // WPF controls need a single threaded apartment

        public static void RunSta(Action action)
        {
            ExceptionDispatchInfo error = null;

            Thread thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception e)
                {
                    error = ExceptionDispatchInfo.Capture(e);
                }
            } );

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            error?.Throw();
        }

        public static (PositionView view, PositionViewModel viewModel) NewView(Position position = null)
        {
            PositionViewModel viewModel = new PositionViewModel(position ?? new Position());

            return (new PositionView(viewModel), viewModel);
        }
    }
}
