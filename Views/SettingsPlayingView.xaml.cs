using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Check.Views
{
    public partial class SettingsPlayingView
    {
        #region Constructors

        internal SettingsPlayingView(PositionView positionView)
        {
            Debug.Assert(positionView != null);

            InitializeComponent();

            PositionView = positionView;

            Grid gridPlaying = new Grid { Margin = new Thickness(16d, 16d, 16d, 0d ) } ;

            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );
            gridPlaying.   RowDefinitions.Add(new    RowDefinition { Height = new GridLength( 40D) } );

            gridPlaying.ColumnDefinitions.Add(new ColumnDefinition { Width  = new GridLength(210d) } );
            gridPlaying.ColumnDefinitions.Add(new ColumnDefinition { Width  = new GridLength(210d) } );

            Button   buttonUndoMove             = new Button   { Content = new TextBlock { Text = "Undo last action"      , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Undo last action <Ctrl+Z>"                                                                        } ; buttonUndoMove         .Click += OnUndoMove             ; Grid.SetRow(buttonUndoMove            , 0); Grid.SetColumn(buttonUndoMove            , 0); gridPlaying.Children.Add(buttonUndoMove            );
            Button   buttonRedoMove             = new Button   { Content = new TextBlock { Text = "Redo last action"      , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Redo last action <Ctrl+Y>"                                                                        } ; buttonRedoMove         .Click += OnRedoMove             ; Grid.SetRow(buttonRedoMove            , 0); Grid.SetColumn(buttonRedoMove            , 1); gridPlaying.Children.Add(buttonRedoMove            );
            CheckBox checkBoxAutomaticMoves     = new CheckBox { Content = new TextBlock { Text = "Automatic moves"       , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Automatically perform forced moves <Ctrl+A>", VerticalContentAlignment = VerticalAlignment.Center } ;                                                           Grid.SetRow(checkBoxAutomaticMoves    , 1); Grid.SetColumn(checkBoxAutomaticMoves    , 0); gridPlaying.Children.Add(checkBoxAutomaticMoves    );
            CheckBox checkBoxShowAvailableMoves = new CheckBox { Content = new TextBlock { Text = "Show available moves"  , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Show available and used moves <Ctrl+F>"     , VerticalContentAlignment = VerticalAlignment.Center } ;                                                           Grid.SetRow(checkBoxShowAvailableMoves, 1); Grid.SetColumn(checkBoxShowAvailableMoves, 1); gridPlaying.Children.Add(checkBoxShowAvailableMoves);
            CheckBox checkBoxIntermediate       = new CheckBox { Content = new TextBlock { Text = "Intermediate positions", VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Show intermediate positions <Ctrl+I>"       , VerticalContentAlignment = VerticalAlignment.Center } ;                                                           Grid.SetRow(checkBoxIntermediate      , 2); Grid.SetColumn(checkBoxIntermediate      , 0); gridPlaying.Children.Add(checkBoxIntermediate      );
            Button   buttonLoadPosition         = new Button   { Content = new TextBlock { Text = "Load stored position"  , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Load stored position <Ctrl+L>"                                                                    } ; buttonLoadPosition     .Click += OnLoadPosition         ; Grid.SetRow(buttonLoadPosition        , 3); Grid.SetColumn(buttonLoadPosition        , 0); gridPlaying.Children.Add(buttonLoadPosition        );
            Button   buttonSavePosition         = new Button   { Content = new TextBlock { Text = "Save current position" , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Save current position <Ctrl+S>"                                                                   } ; buttonSavePosition     .Click += OnSavePosition         ; Grid.SetRow(buttonSavePosition        , 3); Grid.SetColumn(buttonSavePosition        , 1); gridPlaying.Children.Add(buttonSavePosition        );
            Button   buttonStartPosition        = new Button   { Content = new TextBlock { Text = "To start position"     , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="To start position <Ctrl+N>"                                                                       } ; buttonStartPosition    .Click += OnStartPosition        ; Grid.SetRow(buttonStartPosition       , 4); Grid.SetColumn(buttonStartPosition       , 0); gridPlaying.Children.Add(buttonStartPosition       );
            Button   buttonSpecialPosition      = new Button   { Content = new TextBlock { Text = "To special position"   , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="To special position <Ctrl+Shift+N>"                                                               } ; buttonSpecialPosition  .Click += OnSpecialPosition      ; Grid.SetRow(buttonSpecialPosition     , 4); Grid.SetColumn(buttonSpecialPosition     , 1); gridPlaying.Children.Add(buttonSpecialPosition     );
            Button   buttonMove                 = new Button   { Content = new TextBlock { Text = "Do a move"             , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Do a move <Ctrl+M>"                                                                               } ; buttonMove             .Click += OnMove                 ; Grid.SetRow(buttonMove                , 5); Grid.SetColumn(buttonMove                , 0); gridPlaying.Children.Add(buttonMove                );
            Button   buttonPlay                 = new Button   { Content = new TextBlock { Text = "Play until end"        , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Play until end <Ctrl+P>"                                                                          } ; buttonPlay             .Click += OnPlay                 ; Grid.SetRow(buttonPlay                , 5); Grid.SetColumn(buttonPlay                , 1); gridPlaying.Children.Add(buttonPlay                );
            Button   buttonFlipBoard            = new Button   { Content = new TextBlock { Text = "Flip the board"        , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Flip the board"                                                                                   } ; buttonFlipBoard        .Click += OnFlipBoard            ; Grid.SetRow(buttonFlipBoard           , 6); Grid.SetColumn(buttonFlipBoard           , 0); gridPlaying.Children.Add(buttonFlipBoard           );
            Button   buttonFlipTurn             = new Button   { Content = new TextBlock { Text = "Flip whose turn it is" , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Flip whose turn it is"                                                                            } ; buttonFlipTurn         .Click += OnFlipTurn             ; Grid.SetRow(buttonFlipTurn            , 6); Grid.SetColumn(buttonFlipTurn            , 1); gridPlaying.Children.Add(buttonFlipTurn            );
            Button   buttonSolve                = new Button   { Content = new TextBlock { Text = "Solve combination"     , VerticalAlignment = VerticalAlignment.Center }, Height = 28d, Margin = new Thickness(4d), ToolTip="Solve combination"                                                                                } ; buttonSolve            .Click += OnSolveCombination     ; Grid.SetRow(buttonSolve               , 7); Grid.SetColumn(buttonSolve               , 0); gridPlaying.Children.Add(buttonSolve               );

            PositionView.UndoOrRedoChanged += () =>
            {
                buttonUndoMove.IsEnabled = PositionView.CanUndo;
                buttonRedoMove.IsEnabled = PositionView.CanRedo;
            } ;

            checkBoxAutomaticMoves    .SetBinding(ToggleButton.IsCheckedProperty, new Binding { Source = PositionView, Path = new PropertyPath("AutomaticMoves"              ), Mode = BindingMode.TwoWay } );
            checkBoxShowAvailableMoves.SetBinding(ToggleButton.IsCheckedProperty, new Binding { Source = PositionView, Path = new PropertyPath("ShowAvailableMoves"          ), Mode = BindingMode.TwoWay } );
            checkBoxIntermediate      .SetBinding(ToggleButton.IsCheckedProperty, new Binding { Source = PositionView, Path = new PropertyPath("DisplayIntermediatePositions"), Mode = BindingMode.TwoWay } );

            Content = gridPlaying;

#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            void OnUndoMove             (object sender, RoutedEventArgs e) { PositionView.UndoLastAction                    (); }
            void OnRedoMove             (object sender, RoutedEventArgs e) { PositionView.RedoLastAction                    (); }
            void OnLoadPosition         (object sender, RoutedEventArgs e) { PositionView.LoadPosition                      (); }
            void OnSavePosition         (object sender, RoutedEventArgs e) { PositionView.SavePosition                      (); }
            void OnStartPosition        (object sender, RoutedEventArgs e) { PositionView.ToStartPosition                   (); }
            void OnSpecialPosition      (object sender, RoutedEventArgs e) { PositionView.ToSpecialPosition                 (); }
            void OnMove                 (object sender, RoutedEventArgs e) { PositionView.MoveRandom                        (); }
            void OnPlay                 (object sender, RoutedEventArgs e) { PositionView.PlayRandom                        (); }
            void OnFlipBoard            (object sender, RoutedEventArgs e) { PositionView.FlipBoard                         (); }
            void OnFlipTurn             (object sender, RoutedEventArgs e) { PositionView.FlipTurn                          (); }
            void OnSolveCombination     (object sender, RoutedEventArgs e) { PositionView.SolveCombination                  (); }
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        }

        #endregion

        #region Private properties

        private PositionView PositionView { get; }

        #endregion
    }
}
