using Check.Models;
using Check.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using static Check.ViewModels.FieldViewModel;
// ReSharper disable LocalizableElement

namespace Check.Views
{
    public partial class PositionView : INotifyPropertyChanged
    {
        #region Enumerations

        public enum OperationStatusEnum
        {
            Playing,
            Editing,
            Selecting
        }

        #endregion

        #region Constants

        private const int NumberOfRows          = 10;
        private const int NumberOfColumns       = 10;

        private const int NumberOfRowsOrColumns = 10;

        private const int NumberOfRows1         = NumberOfRows    - 1;
        private const int NumberOfColumns1      = NumberOfColumns - 1;

        private const int NumberOfFields        = 50;
        private const int NumberOfFields2       = NumberOfFields / 2;

        private const int DisplayOfIntermediatePositionsDelay = 1000;

        #endregion

        #region Delegates and events

        public event PropertyChangedEventHandler PropertyChanged;

        //[NotifyPropertyChangedInvocator]
        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            try
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            catch
            {
                // Do nothing
            }
        }

        public delegate void UndoOrRedoChangedDelegate()                ;
        public event         UndoOrRedoChangedDelegate UndoOrRedoChanged;

        private void OnUndoOrRedoChanged()
        {
            UndoOrRedoChanged?.Invoke();
        }

        public event Action OperationStatusChanged;

        #endregion

        #region Constructors

        internal PositionView(PositionViewModel positionViewModel)
        {
            Debug.Assert(positionViewModel != null);

            InitializeComponent();

            PositionViewModel = positionViewModel;

            UndoActionStack   = new StackExt<IUndoableAction>(); UndoActionStack.UndoOrRedoChanged += OnUndoOrRedoChanged;
            RedoActionStack   = new StackExt<IUndoableAction>(); RedoActionStack.UndoOrRedoChanged += OnUndoOrRedoChanged;

            Grid = new Grid();

            for (int index = 0; index < NumberOfRowsOrColumns; index += 1)
            {
                Grid.ColumnDefinitions.Add(new ColumnDefinition { Width  = new GridLength(50d) } );
                Grid.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength(50d) } );
            }

            FieldViewModels = new FieldViewModel[NumberOfFields];
            FieldViews      = new FieldView     [NumberOfFields];
            Borders         = new Border        [NumberOfFields];

            FieldToBackgroundColorConverterFill fieldToBackgroundColorConverterFill = new FieldToBackgroundColorConverterFill();

            int       delta = 0;
            int  fieldIndex = 1;

            for (int rowIndex = 0; rowIndex < NumberOfRows; rowIndex += 1)
            {
                bool  lastRow = rowIndex == (NumberOfRows1);

                for (int columnIndex = 0; columnIndex < NumberOfColumns; columnIndex += 2)
                {
                    int      columnBorder    = columnIndex + delta    ;
                    int      columnFieldView = columnIndex - delta + 1;

                    bool lastColumnBorder    = columnBorder    == NumberOfColumns1;

                    Border       border1 =                           new Border { Background = Brushes.White     , BorderBrush = Brushes.Black, BorderThickness = new Thickness(1d, 1d, lastColumnBorder    ? 1d : 0d, lastRow ? 1d : 0d) } ;
                    Border       border2 = Borders[fieldIndex - 1] = new Border { Background = Brushes.SandyBrown, BorderBrush = Brushes.Black                                                                                            } ;

                    FieldViewModel fieldViewModel = FieldViewModels[fieldIndex - 1] = new FieldViewModel(      positionViewModel, fieldIndex);
                    FieldView      fieldView      = FieldViews     [fieldIndex - 1] = new FieldView     (this,    fieldViewModel, fieldIndex);

                    border2.SetBinding(Border.BackgroundProperty, new Binding { Source = fieldViewModel, Path = new PropertyPath(nameof(FieldViewModel.FieldStatus)), Converter = fieldToBackgroundColorConverterFill, ConverterParameter = this } );

                    fieldIndex += 1;

                    Grid.SetRow   (border1  , rowIndex        );
                    Grid.SetColumn(border1  , columnBorder    );

                    Grid.SetRow   (border2  , rowIndex        );
                    Grid.SetColumn(border2  , columnFieldView);

                    Grid.SetRow   (fieldView, rowIndex       );
                    Grid.SetColumn(fieldView, columnFieldView);

                    Grid.Children.Add(border1  );
                    Grid.Children.Add(border2  );

                    Grid.Children.Add(fieldView);
                }

                delta = 1 - delta;
            }

          //SetBindings();
            SetBorders ();

            Content     = Grid;

            DataContext = positionViewModel;

            ResetStatus();

            IndicatePossibleFromFields();

            Loaded += (sender, ea) =>
            {
                OnUndoOrRedoChanged();

                OnPropertyChanged(nameof(AutomaticMoves              ));
                OnPropertyChanged(nameof(ShowAvailableMoves          ));
                OnPropertyChanged(nameof(DisplayIntermediatePositions));
            } ;
        }

        //private void SetBindings()
        //{
        //    FieldToBackgroundColorConverterFill fieldToBackgroundColorConverterFill = new FieldToBackgroundColorConverterFill();
        //
        //    int       delta = 0;
        //    int  fieldIndex = 1;
        //
        //    for (int rowIndex = 0; rowIndex < NumberOfRows; rowIndex += 1)
        //    {
        //        for (int columnIndex = 0; columnIndex < NumberOfColumns; columnIndex += 2)
        //        {
        //            Border         border2        = Borders        [fieldIndex - 1];
        //            FieldViewModel fieldViewModel = FieldViewModels[fieldIndex - 1];
        //
        //            border2.SetBinding(Border.BackgroundProperty, new Binding { Source = fieldViewModel, Path = new PropertyPath(nameof(FieldViewModel.FieldStatus)), Converter = fieldToBackgroundColorConverterFill, ConverterParameter = this } );
        //
        //            fieldIndex += 1;
        //        }
        //
        //        delta = 1 - delta;
        //    }
        //}

        //private void ClearBindings()
        //{
        //    FieldToBackgroundColorConverterFill fieldToBackgroundColorConverterFill = new FieldToBackgroundColorConverterFill();
        //
        //    int       delta = 0;
        //    int  fieldIndex = 1;
        //
        //    for (int rowIndex = 0; rowIndex < NumberOfRows; rowIndex += 1)
        //    {
        //        for (int columnIndex = 0; columnIndex < NumberOfColumns; columnIndex += 2)
        //        {
        //            BindingOperations.ClearBinding(Borders[fieldIndex - 1], Border.BackgroundProperty);
        //
        //            fieldIndex += 1;
        //        }
        //
        //        delta = 1 - delta;
        //    }
        //}

        #endregion

        #region Event handlers

        internal void OnFieldMouseEnter(int fieldIndex, FieldViewModel fieldViewModel)
        {
            Debug.Assert(fieldViewModel != null);

            if (! Busy)
            {
                switch (OperationStatus)
                {
                    case OperationStatusEnum.Playing:
                        switch (PositionStatus)
                        {
                            case PositionViewModel.PositionStatusEnum.Default:
                                if (Position.PossibleMoves.Any(move => (move.FromField == fieldIndex)))
                                {
                                    fieldViewModel.FieldStatus = FieldStatusEnum.MouseOverCanBeFrom;

                                    IndicatePossibleTakeFields(fieldIndex, FieldStatusEnum.CanBeTaken);
                                }
                                break;
                            case PositionViewModel.PositionStatusEnum.FromGiven:
                                if (Position.PossibleMoves.Any(move => (move.FromField == FromFieldIndex) && (move.ToField == fieldIndex))) fieldViewModel.FieldStatus = FieldStatusEnum.MouseOverCanBeTo  ;
                                break;
                            case PositionViewModel.PositionStatusEnum.TakeInProgress:
                                // Do nothing
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(PositionStatus), "Invalid switch value");
                        }
                        break;
                    case OperationStatusEnum.Editing  :
                    case OperationStatusEnum.Selecting:
                        fieldViewModel.FieldStatus = FieldStatusEnum.EditingMouseOver;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(OperationStatus), "Invalid switch value");
                }
            }
        }

        internal void OnFieldMouseLeave(int fieldIndex, FieldViewModel fieldViewModel)
        {
            Debug.Assert(fieldViewModel != null);

            if (! Busy)
            {
                switch (OperationStatus)
                {
                    case OperationStatusEnum.Playing:
                        switch (PositionStatus)
                        {
                            case PositionViewModel.PositionStatusEnum.Default:
                                if (fieldViewModel.FieldStatus == FieldStatusEnum.MouseOverCanBeFrom) fieldViewModel.FieldStatus = FieldStatusEnum.CanBeFrom;

                                IndicatePossibleTakeFields(fieldIndex, FieldStatusEnum.Default);
                                break;
                            case PositionViewModel.PositionStatusEnum.FromGiven:
                                if (fieldViewModel.FieldStatus == FieldStatusEnum.MouseOverCanBeTo  ) fieldViewModel.FieldStatus = FieldStatusEnum.CanBeTo  ;
                                break;
                            case PositionViewModel.PositionStatusEnum.TakeInProgress:
                                // Do nothing
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(PositionStatus), "Invalid switch value");
                        }
                        break;
                    case OperationStatusEnum.Editing:
                        fieldViewModel.FieldStatus = FieldStatusEnum.Editing;
                        break;
                    case OperationStatusEnum.Selecting:
                        Debug.Assert(SettingsEditingView != null);

                        fieldViewModel.FieldStatus = FieldStatusEnum.Editing;

                        switch (fieldViewModel.FieldContent)
                        {
                            case Field.FieldContentEnum.Empty    : if (SettingsEditingView.FieldContent == Field.FieldContentEnum.Empty    ) fieldViewModel.FieldStatus = FieldStatusEnum.EditingSelected; break;
                            case Field.FieldContentEnum.WhiteMan : if (SettingsEditingView.FieldContent == Field.FieldContentEnum.WhiteMan ) fieldViewModel.FieldStatus = FieldStatusEnum.EditingSelected; break;
                            case Field.FieldContentEnum.BlackMan : if (SettingsEditingView.FieldContent == Field.FieldContentEnum.BlackMan ) fieldViewModel.FieldStatus = FieldStatusEnum.EditingSelected; break;
                            case Field.FieldContentEnum.WhiteKing: if (SettingsEditingView.FieldContent == Field.FieldContentEnum.WhiteKing) fieldViewModel.FieldStatus = FieldStatusEnum.EditingSelected; break;
                            case Field.FieldContentEnum.BlackKing: if (SettingsEditingView.FieldContent == Field.FieldContentEnum.BlackKing) fieldViewModel.FieldStatus = FieldStatusEnum.EditingSelected; break;
                            case Field.FieldContentEnum.Taken    :
                            default:
                                throw new ArgumentOutOfRangeException(nameof(fieldViewModel.FieldContent), "Invalid switch value");
                        }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(OperationStatus), "Invalid switch value");
                }
            }
        }

        internal async Task OnFieldMouseLeftButtonDown(int fieldIndex, FieldViewModel fieldViewModel)
        {
            Debug.Assert(fieldViewModel != null);

            if (! Busy)
            {
                switch (OperationStatus)
                {
                    case OperationStatusEnum.Playing:
                        switch (PositionStatus)
                        {
                            case PositionViewModel.PositionStatusEnum.Default:
                                await CheckIfFieldCanBeFrom(fieldIndex, fieldViewModel);
                                break;
                            case PositionViewModel.PositionStatusEnum.FromGiven:
                                if (fieldIndex == FromFieldIndex)
                                {
                                    SetDefaultStatus();
                                }
                                else
                                {
                                    List<Move> possibleMoves = Position.PossibleMoves.Where(move => (move.FromField == FromFieldIndex) && (move.ToField == fieldIndex)).ToList();

                                    if (possibleMoves.Count > 0)
                                    {
                                        await HandleMoveExt(possibleMoves.First());
                                    }
                                    else
                                    {
                                        if (! await CheckIfFieldCanBeFrom(fieldIndex, fieldViewModel))
                                        {
                                            SetDefaultStatus();
                                        }
                                    }
                                }
                                break;
                            case PositionViewModel.PositionStatusEnum.TakeInProgress:
                                // Do nothing
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(PositionStatus), "Invalid switch value");
                        }
                        break;
                    case OperationStatusEnum.Editing:
                        Debug.Assert(SettingsEditingView != null);

                        if (fieldViewModel.FieldContent != SettingsEditingView.FieldContent)
                        {
                            PushUndoStack(new UndoablePositionAction(this, Position.Copy(), PositionActionIndexEnum.ClearBoard));

                            fieldViewModel.FieldContent = SettingsEditingView.FieldContent;
                        }

                        fieldViewModel.Refresh();
                        break;
                    case OperationStatusEnum.Selecting:
                        SettingsEditingView.FieldContent = fieldViewModel.FieldContent;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(OperationStatus), "Invalid switch value");
                }
            }
        }

        internal async Task CheckForControlKeys(KeyEventArgs ea)
        {
            base.OnKeyDown(ea);

            if (CanPlay)
            {
                if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
                {
                    switch (ea.Key)
                    {
                        case Key.Tab:
                            SwitchOperationStatus(OperationStatusEnum.Editing);

                            ea.Handled = true;
                            break;
                        case Key.A:
                            AutomaticMoves = ! AutomaticMoves;

                            ea.Handled = true;
                            break;
                        case Key.F:
                            ShowAvailableMoves = ! ShowAvailableMoves;

                            ea.Handled = true;
                            break;
                        case Key.I:
                            DisplayIntermediatePositions = ! DisplayIntermediatePositions;

                            ea.Handled = true;
                            break;
                        case Key.L:
                            LoadPosition();

                            ea.Handled = true;
                            break;
                        case Key.M:
                            MoveRandom();

                            ea.Handled = true;
                            break;
                        case Key.N:
                            if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                            {
                                ToSpecialPosition();
                            }
                            else
                            {
                                ToStartPosition();
                            }

                            ea.Handled = true;
                            break;
                        case Key.P:
                            await PlayRandom();

                            ea.Handled = true;
                            break;
                        case Key.S:
                            SavePosition();

                            ea.Handled = true;
                            break;
                        case Key.W:
                            await SolveCombination();

                            ea.Handled = true;
                            break;
                        case Key.Y:
                            await RedoByKey();

                            ea.Handled = false;
                            break;
                        case Key.Z:
                            await UndoByKey();

                            ea.Handled = false;
                            break;
                    }
                }
                else
                {
                    switch (ea.Key)
                    {
                        case Key.Add    :
                        case Key.OemPlus:
                            if (DelayOfDisplayOfIntermediatePositions ==   1)
                            {
                                DelayOfDisplayOfIntermediatePositions  = 100;
                            }
                            else
                            {
                                DelayOfDisplayOfIntermediatePositions += 100;
                            }

                            ea.Handled = true;
                            break;
                        case Key.Subtract:
                        case Key.OemMinus:
                            if (DelayOfDisplayOfIntermediatePositions == 100)
                            {
                                DelayOfDisplayOfIntermediatePositions  =   1;
                            }
                            else
                            {
                                DelayOfDisplayOfIntermediatePositions -= 100;
                            }

                            ea.Handled = true;
                            break;
                    }
                }
            }
            else if (CanEdit && ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control))
            {
                // Editing supports undo and redo, and loading, saving and going to the start or special position

                switch (ea.Key)
                {
                    case Key.Tab:
                        SwitchOperationStatus(OperationStatusEnum.Playing);

                        ea.Handled = true;
                        break;
                    case Key.L:
                        LoadPosition();

                        ea.Handled = true;
                        break;
                    case Key.S:
                        SavePosition();

                        ea.Handled = true;
                        break;
                    case Key.N:
                        if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                        {
                            ToSpecialPosition();
                        }
                        else
                        {
                            ToStartPosition();
                        }

                        ea.Handled = true;
                        break;
                    case Key.Y:
                        await RedoByKey();

                        ea.Handled = false;
                        break;
                    case Key.Z:
                        await UndoByKey();

                        ea.Handled = false;
                        break;
                }
            }
        }

        private async Task UndoByKey()
        {
            if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                while (UndoActionStack.Count > 0)
                {
                    UndoLastAction();

                    await PauseIfRequired();
                }
            }
            else
            {
                UndoLastAction();
            }
        }

        private async Task RedoByKey()
        {
            if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                while (RedoActionStack.Count > 0)
                {
                    RedoLastAction();

                    await PauseIfRequired();
                }
            }
            else
            {
                RedoLastAction();
            }
        }

        #endregion

        #region Public properties

        private bool _automaticMoves = Properties.Settings.Default.AutomaticMoves;
        public  bool  AutomaticMoves
        {
            get => _automaticMoves;
            set
            {
                if (_automaticMoves != value)
                {
                    _automaticMoves  = value;

                    Properties.Settings.Default.AutomaticMoves = value;
                    Properties.Settings.Default.Save();

                    OnPropertyChanged();
                }
            }
        }

        private bool _showAvailableMoves = Properties.Settings.Default.ShowAvailableMoves;
        public  bool  ShowAvailableMoves
        {
            get =>  _showAvailableMoves;
            set
            {
                if (_showAvailableMoves != value)
                {
                    _showAvailableMoves  = value;

                    Properties.Settings.Default.ShowAvailableMoves = value;
                    Properties.Settings.Default.Save();

                    RefreshFields();

                    OnPropertyChanged();
                }
            }
        }

        private bool _displayIntermediatePositions = Properties.Settings.Default.DisplayIntermediatePositions;
        public  bool  DisplayIntermediatePositions
        {
            get => _displayIntermediatePositions;
            set
            {
                if (_displayIntermediatePositions != value)
                {
                    _displayIntermediatePositions = value;

                    Properties.Settings.Default.DisplayIntermediatePositions = value;
                    Properties.Settings.Default.Save();

                    OnPropertyChanged();
                }
            }
        }

        internal bool CanUndo => UndoActionStack.Count > 0;
        internal bool CanRedo => RedoActionStack.Count > 0;

        internal SettingsEditingView  SettingsEditingView { get; set; }

        #endregion

        #region Private properties

        private  Grid                 Grid              { get;      }
        private  PositionViewModel    PositionViewModel { get;      }
        private  FieldViewModel[]     FieldViewModels   { get;      }
        private  FieldView     []     FieldViews        { get;      }
        private  Border        []     Borders           { get;      }

        private  bool                 Busy              { get; set; }

        private  OperationStatusEnum _operationStatus = OperationStatusEnum.Playing;
        public   OperationStatusEnum  OperationStatus
        {
            get => _operationStatus;
            set
            {
                if (_operationStatus != value)
                {
                    _operationStatus  = value;

                    switch (value)
                    {
                        case OperationStatusEnum.Playing:
                            Position.GetMovesAndTakes();

                            PositionViewModel.RecordPosition(); // The result of editing

                            SetDefaultStatus();
                            break;
                        case OperationStatusEnum.Editing  :
                        case OperationStatusEnum.Selecting:
                            ShowEditingMode();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException(nameof(value), "Invalid switch value");
                    }

                    OperationStatusChanged?.Invoke();
                }
            }
        }

        // Use this when the user switches between playing and editing; undo and redo set OperationStatus directly

        internal void SwitchOperationStatus(OperationStatusEnum value)
        {
            if (OperationStatus != value)
            {
                PushUndoStack(new UndoableOperationStatus(this, OperationStatus, value));

                OperationStatus = value;
            }
        }

        private bool CanPlay => (OperationStatus == OperationStatusEnum.Playing) && (! Busy);
        private bool CanEdit => (OperationStatus == OperationStatusEnum.Editing) && (! Busy);

        private Position Position
        {
            get => PositionViewModel?.Position;
            set
            {
                PositionViewModel.Position = value;

                ResetStatus();

                IndicatePossibleFromFields();
            }
        }

        private PositionViewModel.PositionStatusEnum PositionStatus
        {
            get =>  PositionViewModel?.PositionStatus ?? PositionViewModel.PositionStatusEnum.Default;
            set
            {
                if (PositionViewModel != null) { PositionViewModel.PositionStatus = value; }
            }
        }

        private int  FromFieldIndex { get; set; }

        private int _delayOfDisplayOfIntermediatePositions = Properties.Settings.Default.DelayOfDisplayOfIntermediatePositions;
        private int  DelayOfDisplayOfIntermediatePositions
        {
            get => _delayOfDisplayOfIntermediatePositions;
            set
            {
                if (_delayOfDisplayOfIntermediatePositions != value)
                {
                    if ((value >= 0) && (value <= 1000))
                    {
                        if (value == 0) value = 1;

                       _delayOfDisplayOfIntermediatePositions = value;

                        Properties.Settings.Default.DelayOfDisplayOfIntermediatePositions = value;
                        Properties.Settings.Default.Save();
                    }
                }
            }
        }

        #endregion

        #region Actions

        public void ToStartPosition()
        {
            PushUndoStack(new UndoablePositionAction(this, Position.Copy(), PositionActionIndexEnum.ClearBoard));

            Position.Initialize(true);

            PositionViewModel.RecordPosition();

            ResetStatus();

            IndicateStatus();
        }

        public void ToSpecialPosition()
        {
            PushUndoStack(new UndoablePositionAction(this, Position.Copy(), PositionActionIndexEnum.ClearBoard));

            Position.Initialize(false);

            PositionViewModel.RecordPosition();

            ResetStatus();

            IndicateStatus();
        }

        public void LoadPosition()
        {
            if (! Busy) // Not CanPlay: also possible while editing
            {
                Busy = true;

                try
                {
                    Position positionCopy = Position.Copy();

                    if (Position.Load())
                    {
                        PositionViewModel.RecordPosition();

                        ResetStatus();

                        IndicateStatus();

                        PushUndoStack(new UndoablePositionAction(this, positionCopy, PositionActionIndexEnum.ClearBoard));
                    }
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public void SavePosition()
        {
            if (! Busy) // Not CanPlay: also possible while editing
            {
                Busy = true;

                try
                {
                    Position.Save();
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public void MoveRandom()
        {
            if (CanPlay)
            {
                Busy = true;

                try
                {
                    ResetStatus();

                    Move move = PositionViewModel.MoveRandom();

                    if  (move.IsValid)
                    {
                        SetDefaultStatus();

                        PushUndoStack(new UndoableMove(this, move));
                    }
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public async Task PlayRandom()
        {
            if (CanPlay)
            {
                Busy = true;

                try
                {
                    ResetStatus();

                    await PositionViewModel.PlayRandom(PauseIfRequiredExt);

                    RefreshFields();
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public async Task SolveCombination()
        {
            if (CanPlay)
            {
                Busy = true;

                try
                {
                    ResetStatus();

                    Move bestMove = await PositionViewModel.SolveCombination(PauseIfRequired);

                    if  (bestMove.IsValid)
                    {
                        Position.MoveInSitu(ref bestMove);

                        PositionViewModel.RecordPosition();

                        RefreshFields();

                        PushUndoStack(new UndoableMove(this, bestMove));
                    }

                    Position.GetMovesAndTakes();

                    SetDefaultStatus();

                    await CheckAutomaticMoves();
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public void ClearBoard()
        {
            PushUndoStack(new UndoablePositionAction(this, Position.Copy(), PositionActionIndexEnum.ClearBoard));

            Position.Clear();

            Position.GetMovesAndTakes();

            PositionViewModel.RecordPosition();

            SetDefaultStatus();
        }

        public void FlipBoard()
        {
            FlipBoardWork();

            PushUndoStack(new UndoableSimpleAction(this, SimpleActionIndexEnum.FlipBoard));
        }

        private void FlipBoardWork()
        {
            // This could also be done with a RenderTransform, maybe combined with an animation

            if (! Busy) // Not CanPlay: undo and redo are also possible while editing
            {
                Busy = true;

                try
                {
                    for (int fieldIndex1 = 0; fieldIndex1 < NumberOfFields2; fieldIndex1 += 1)
                    {
                        int  fieldIndex2 = NumberOfFields - fieldIndex1 - 1;

                        FieldView fieldView1  = FieldViews[fieldIndex1];
                        FieldView fieldView2  = FieldViews[fieldIndex2];

                        Border    border21    = Borders  [fieldIndex1];
                        Border    border22    = Borders  [fieldIndex2];

                        int       tempRow1    = Grid.GetRow   (fieldView1) ;
                        int       tempRow2    = Grid.GetRow   (fieldView2) ;
                        int       tempColumn1 = Grid.GetColumn(fieldView1) ;
                        int       tempColumn2 = Grid.GetColumn(fieldView2) ;

                        Grid.SetRow   (fieldView1, tempRow2   );
                        Grid.SetColumn(fieldView1, tempColumn2);

                        Grid.SetRow   (border21  , tempRow2   );
                        Grid.SetColumn(border21  , tempColumn2);

                        Grid.SetRow   (fieldView2, tempRow1   );
                        Grid.SetColumn(fieldView2, tempColumn1);

                        Grid.SetRow   (border22  , tempRow1   );
                        Grid.SetColumn(border22  , tempColumn1);

                        Grid.Children.Remove(fieldView1);
                        Grid.Children.Remove(fieldView2);
                        Grid.Children.Add   (fieldView1);
                        Grid.Children.Add   (fieldView2);
                    }

                    SetBorders();

                    IndicateStatus();
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public void FlipTurn()
        {
            FlipTurnWork();

            PushUndoStack(new UndoableSimpleAction(this, SimpleActionIndexEnum.FlipTurn));
        }

        private void FlipTurnWork()
        {
            if (! Busy) // Not CanPlay: undo and redo are also possible while editing
            {
                Busy = true;

                try
                {
                    Position.FlipTurn();

                    Position.GetMovesAndTakes();

                    PositionViewModel.RecordPosition();

                    SetDefaultStatus();
                }
                finally
                {
                    Busy = false;
                }
            }
        }

        public void ShowEditingMode()
        {
            foreach (FieldViewModel fieldViewModel in FieldViewModels)
            {
                fieldViewModel.StartEditingMode();
            }
        }

        #endregion

        #region Support methods

        private async Task<bool> CheckAutomaticMoves(int fieldIndex = 0)
        {
            bool result = false;

            if (AutomaticMoves)
            {
                bool tempDisplay =          DisplayIntermediatePositions;
                int  tempDelay   = DelayOfDisplayOfIntermediatePositions;

                try
                {
                             DisplayIntermediatePositions = true;
                    DelayOfDisplayOfIntermediatePositions = DisplayOfIntermediatePositionsDelay;

                    int  numberOfMoves = (fieldIndex == 0) ? Position.NumberOfMoves                  : Position.PossibleMovesFromCount(fieldIndex)                 ;
                    Move move          = (fieldIndex == 0) ? Position.PossibleMoves.FirstOrDefault() : Position.PossibleMovesFrom     (fieldIndex).FirstOrDefault();

                    while (numberOfMoves == 1)
                    {
                        result = true;

                        await PauseIfRequired();

                        HandleMove(move);

                        numberOfMoves = Position.NumberOfMoves                 ;
                        move          = Position.PossibleMoves.FirstOrDefault();
                    }
                }
                finally
                {
                             DisplayIntermediatePositions = tempDisplay;
                    DelayOfDisplayOfIntermediatePositions = tempDelay;
                }
            }

            return result;
        }

        private async Task<bool> CheckIfFieldCanBeFrom(int fieldIndex, FieldViewModel fieldViewModel)
        {
            bool result      ;
            bool movePossible;

            switch (Position.PossibleMovesFromCount(fieldIndex))
            {
                case 0:
                    result       =   false;
                    movePossible =   false;
                    break;
                case 1:
                    result       =   true ;
                    movePossible = ! await CheckAutomaticMoves(fieldIndex);
                    break;
                default:
                    result       =   true ;
                    movePossible =   true ;
                    break;
            }

            if (movePossible)
            {
                ResetStatus();

                fieldViewModel.FieldStatus = FieldStatusEnum.FromGiven;

                IndicatePossibleToFields  (fieldIndex);
                IndicatePossibleTakeFields(fieldIndex, FieldStatusEnum.CanBeTaken);

                FromFieldIndex = fieldIndex;

                PositionStatus = PositionViewModel.PositionStatusEnum.FromGiven;
            }

            return result;
        }

        private async Task PauseIfRequired()
        {
            if (DisplayIntermediatePositions && (DelayOfDisplayOfIntermediatePositions > 1))
            {
                RefreshFields();

                await Task.Delay(DelayOfDisplayOfIntermediatePositions);
            }
        }

        private async Task PauseIfRequiredExt(Move move)
        {
            await PauseIfRequired();

            PushUndoStack(new UndoableMove(this, move));
        }

        internal void PushUndoStack(IUndoableAction undoableAction)
        {
            // A new action invalidates everything that could have been redone

            RedoActionStack.Clear();

            UndoActionStack.Push(undoableAction);
        }

        private void SetBorders()
        {
            foreach (Border border in Borders)
            {
                double bottom = (Grid.GetRow   (border) ==    NumberOfRows1) ? 1d : 0d;
                double right  = (Grid.GetColumn(border) == NumberOfColumns1) ? 1d : 0d;

                border.BorderThickness = new Thickness(1d, 1d, right, bottom);
            }
        }

        private void SetPosition(Position position)
        {
            position.GetMovesAndTakes();

            Position = position;

            IndicateStatus();
        }

        #endregion

        #region User interface update methods

        private void UpdateUserInterface()
        {
            // ResetStatus               (): clear statuses of all fields and trigger bindings for all fields
            // Position.GetMovesAndTakes (): get all moves and takes in a new Position
            // IndicatePossibleFromFields(): for all moves set From field  status
            // IndicatePossibleToFields  (): for one move  set To   field  status
            // IndicatePossibleTakeFields(): for one move  set Take fields statuses
            // SetDefaultStatus          (): 
            // RefreshFields             (): trigger bindings for all fields
        }

        private void HandleMove(Move move)
        {
            if ((RedoActionStack.Count > 0) && ((RedoActionStack.Peek() as UndoableMove)?.GetMove().Equals(ref move) == true))
            {
                // The move is the next one in the redo chain: redo it, so the rest of the chain stays available.
                // This must not depend on Busy, because automatic moves can be made while busy.

                RedoTopAction();
            }
            else
            {
                PositionViewModel.Move(ref move);

                Position.GetMovesAndTakes();

                PushUndoStack(new UndoableMove(this, move));

                SetDefaultStatus();
            }
        }

        private async Task HandleMoveExt(Move move)
        {
            HandleMove(move);

            await CheckAutomaticMoves();
        }

        private void IndicatePossibleFromFields(                  ) { foreach (Move move in Position.PossibleMoves                    ) { FieldViewModels[move.FromField - 1].FieldStatus = FieldStatusEnum.CanBeFrom; } }
        private void IndicatePossibleToFields  (int fromFieldIndex) { foreach (Move move in Position.PossibleMovesFrom(fromFieldIndex)) { FieldViewModels[move.  ToField - 1].FieldStatus = FieldStatusEnum.CanBeTo  ; } }
        private void IndicatePossibleTakeFields(int fromFieldIndex, FieldStatusEnum fieldStatus)
        {
            foreach (Move move in Position.PossibleMovesFrom(fromFieldIndex))
            {
                if (move.TakeFields?.Count > 0)
                {
                    foreach (int fieldIndexTake in move.TakeFields)
                    {
                        FieldViewModels[fieldIndexTake - 1].FieldStatus = fieldStatus;
                    }
                }
            }
        }

        private void ResetStatus()
        {
            foreach (FieldViewModel fieldViewModel in FieldViewModels)
            {
                fieldViewModel.ResetStatus();
            }
        }

        private void SetDefaultStatus(FieldViewModel fieldViewModel = null)
        {
            if (fieldViewModel != null) fieldViewModel.FieldStatus = FieldStatusEnum.Default;

            FromFieldIndex = 0;

            PositionStatus = PositionViewModel.PositionStatusEnum.Default;

            ResetStatus();

            IndicateStatus();
        }

        // While playing, show the fields that can be moved from, otherwise show the editing colours

        private void IndicateStatus()
        {
            if (OperationStatus == OperationStatusEnum.Playing)
            {
                IndicatePossibleFromFields();
            }
            else
            {
                ShowEditingMode();
            }
        }

        private void RefreshFields()
        {
            foreach (FieldViewModel fieldViewModel in FieldViewModels)
            {
                fieldViewModel.Refresh();
            }
        }

        #endregion
        
        #region Undo and Redo

        private class StackExt<T> : Stack<T>
        {
            public event UndoOrRedoChangedDelegate UndoOrRedoChanged;

            private void OnUndoOrRedoChanged()
            {
                UndoOrRedoChanged?.Invoke();
            }

            public new void Push(T t)
            {
                base.Push(t);

                OnUndoOrRedoChanged();
            }

            public new void Clear()
            {
                if (Count > 0)
                {
                    base.Clear();

                    OnUndoOrRedoChanged();
                }
            }

            public new T Pop()
            {
                T t = base.Pop();

                OnUndoOrRedoChanged();

                return t;
            }
        }

        private StackExt<IUndoableAction> UndoActionStack { get; }
        private StackExt<IUndoableAction> RedoActionStack { get; }

        public void UndoLastAction()
        {
            if (! Busy)
            {
                //Busy = true;

                //try
                //{
                    if (UndoActionStack.Count > 0)
                    {
                        IUndoableAction undoableAction = UndoActionStack.Pop();
                    
                        RedoActionStack.Push(undoableAction);
                    
                        undoableAction.Undo();
                    }
                //}
                //finally
                //{
                //    Busy = false;
                //}
            }
        }

        public void RedoLastAction()
        {
            if (! Busy)
            {
                RedoTopAction();
            }
        }

        private void RedoTopAction()
        {
            if (RedoActionStack.Count > 0)
            {
                IUndoableAction undoableAction = RedoActionStack.Pop();

                UndoActionStack.Push(undoableAction);

                undoableAction.Redo();
            }
        }

        internal void UndoLastMove(Move move)
        {
            Position.UndoMoveInSitu(ref move);

            Position.GetMovesAndTakes();

            SetDefaultStatus();
        }

        internal void RedoLastMove(Move move)
        {
            Position.MoveInSitu(ref move);

            Position.GetMovesAndTakes();

            PositionViewModel.RecordPosition();

            SetDefaultStatus();
        }

        #endregion

        #region IUndoableAction

        internal enum PositionActionIndexEnum
        {
            NormalPosition,
            SpecialPosition,
            ClearBoard
        }

        internal enum SimpleActionIndexEnum
        {
            FlipBoard,
            FlipTurn
        }

        internal interface IUndoableAction
        {
            void Undo();
            void Redo();
        }

        private abstract class UndoableBase : IUndoableAction
        {
            protected PositionView PositionView { get; set; }

            public abstract void Undo();
            public abstract void Redo();
        }

        private class UndoableMove : UndoableBase
        {
            public UndoableMove(PositionView positionView, Move move)
            {
                Debug.Assert(positionView != null);

                PositionView = positionView;
                Move         = move;
            }

            private Move Move { get; }

            public override void Undo()
            {
                PositionView.UndoLastMove(Move);
            }

            public override void Redo()
            {
                PositionView.RedoLastMove(Move);
            }

            public Move GetMove() => Move;
        }

        private class UndoablePositionAction : UndoableBase
        {
            public UndoablePositionAction(PositionView positionView, Position positionCopy, PositionActionIndexEnum actionIndex)
            {
                Debug.Assert(positionView != null);
                Debug.Assert(positionCopy != null);

                PositionView        = positionView;
                PositionBefore      = positionCopy;
                PositionActionIndex = actionIndex ;
            }

            private Position                PositionBefore      { get; }
            private Position                PositionAfter       { get; set; }
            private PositionActionIndexEnum PositionActionIndex { get; }

            public override void Undo()
            {
                switch (PositionActionIndex)
                {
                    case PositionActionIndexEnum. NormalPosition:
                    case PositionActionIndexEnum.SpecialPosition:
                    case PositionActionIndexEnum.ClearBoard     :
                        // Remember what is being undone, so it can be redone. Always hand out copies: the live position is changed in situ.

                        PositionAfter = PositionView.Position.Copy();

                        PositionView.SetPosition(PositionBefore.Copy());
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(PositionActionIndex), "Invalid switch value");
                }
            }

            public override void Redo()
            {
                switch (PositionActionIndex)
                {
                    case PositionActionIndexEnum. NormalPosition:
                    case PositionActionIndexEnum.SpecialPosition:
                    case PositionActionIndexEnum.ClearBoard     :
                        Debug.Assert(PositionAfter != null);

                        if (PositionAfter != null) PositionView.SetPosition(PositionAfter.Copy());
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(PositionActionIndex), "Invalid switch value");
                }
            }
        }

        private class UndoableOperationStatus : UndoableBase
        {
            public UndoableOperationStatus(PositionView positionView, OperationStatusEnum from, OperationStatusEnum to)
            {
                Debug.Assert(positionView != null);

                PositionView = positionView;
                From         = from;
                To           = to;
            }

            private OperationStatusEnum From { get; }
            private OperationStatusEnum To   { get; }

            public override void Undo() { PositionView.OperationStatus = From; }
            public override void Redo() { PositionView.OperationStatus = To  ; }
        }

        private class UndoableSimpleAction : UndoableBase
        {
            public UndoableSimpleAction(PositionView positionView, SimpleActionIndexEnum simpleActionIndex)
            {
                Debug.Assert(positionView != null);

                PositionView      = positionView;
                SimpleActionIndex = simpleActionIndex;
            }

            private SimpleActionIndexEnum SimpleActionIndex { get; }

            public override void Undo()
            {
                switch (SimpleActionIndex)
                {
                    case SimpleActionIndexEnum.FlipBoard:
                        PositionView.FlipBoardWork();
                        break;
                    case SimpleActionIndexEnum.FlipTurn:
                        PositionView.FlipTurnWork();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(SimpleActionIndex), "Invalid switch value");
                }
            }

            public override void Redo() => Undo();
        }

        #endregion

        #region FieldToBackgroundColorConverterFill

        internal class FieldToBackgroundColorConverterFill : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                Brush result;

                Debug.Assert(targetType   == typeof(Brush));

                PositionView positionView  = parameter as PositionView;

                Debug.Assert(positionView != null);

                FieldStatusEnum fieldStatusEnum = FieldStatusEnum.Default;

                if (value is FieldViewModel fieldViewModel)
                {
                    Debugger.Break();

                    fieldStatusEnum = fieldViewModel.FieldStatus;
                }
                else if (value is FieldStatusEnum @enum)
                {
                    fieldStatusEnum = @enum;
                }

                if (positionView.ShowAvailableMoves)
                {
                    switch (fieldStatusEnum)
                    {
                        case FieldStatusEnum.Default:
                            result = Brushes.SandyBrown;
                            break;
                        case FieldStatusEnum.CanBeFrom:
                        case FieldStatusEnum.CanBeTo:
                            result = Brushes.LightSeaGreen;
                            break;
                        case FieldStatusEnum.MouseOverCanBeFrom:
                        case FieldStatusEnum.MouseOverCanBeTo:
                        case FieldStatusEnum.FromGiven:
                            result = Brushes.Green;
                            break;
                        case FieldStatusEnum.CanBeTaken:
                            result = Brushes.Red;
                            break;
                        case FieldStatusEnum.Editing:
                            result = Brushes.LightSteelBlue;
                            break;
                        case FieldStatusEnum.EditingMouseOver:
                            result = Brushes.Green;
                            break;
                        case FieldStatusEnum.EditingSelected:
                            result = Brushes.Red;
                            break;
                        default:
                            result = Brushes.Transparent;
                            break;
                    }
                }
                else
                {
                    switch (fieldStatusEnum)
                    {
                        case FieldStatusEnum.Default:
                        case FieldStatusEnum.CanBeFrom:
                        case FieldStatusEnum.CanBeTo:
                        case FieldStatusEnum.CanBeTaken:
                            result = Brushes.SandyBrown;
                            break;
                        case FieldStatusEnum.MouseOverCanBeFrom:
                        case FieldStatusEnum.MouseOverCanBeTo:
                        case FieldStatusEnum.FromGiven:
                            result = Brushes.Green;
                            break;
                        default:
                            result = Brushes.Transparent;
                            break;
                    }
                }

                return result;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        #endregion
    }

    public class ByteArrayComparer : IEqualityComparer<byte[]>
    {
        public bool Equals(byte[] x, byte[] y)
        {
            if (x is null || y is null) return false;

            int lengthX  = x.Length;
            int lengthY  = y.Length;

            if (lengthX != lengthY)     return false;

            if (ReferenceEquals(x, y))  return true ;

            return x.AsSpan().SequenceEqual(y.AsSpan());
        }

        public int GetHashCode(byte[] obj)
        {
          //HashCode hash = new HashCode();

          //hash.Add(obj);

          //return hash.ToHashCode();

          //if (obj is null) return 0;

            unchecked
            {
                int hash = 17;
                foreach (var b in obj)
                    hash = hash * 31 + b;
                return hash;
            }
        }
    }}
