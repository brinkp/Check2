using System;
using System.Diagnostics;
using System.Windows.Controls;

namespace Check.Views
{
    public partial class SettingsView
    {
        #region Constructors

        public SettingsView(PositionView positionView)
        {
            InitializeComponent();

            Debug.Assert(positionView != null);

            FontSize = 18d;

            TabControl tabControl = new TabControl();

            tabControl.Items.Add(new TabItem { Header = "Playing", ToolTip = "Switch to playing <Ctrl+Tab>", Content = new SettingsPlayingView(positionView) } );
            tabControl.Items.Add(new TabItem { Header = "Editing", ToolTip = "Switch to editing <Ctrl+Tab>", Content = new SettingsEditingView(positionView) } );

            tabControl.SelectionChanged += (sender, ea) =>
            {
                switch (tabControl.SelectedIndex)
                {
                    case 1: // Editing
                        positionView.SwitchOperationStatus(PositionView.OperationStatusEnum.Editing);
                        break;
                    case 0: // Playing
                        positionView.SwitchOperationStatus(PositionView.OperationStatusEnum.Playing);
                        break;
                    case -1: // No selection while the tabs are being (re)built
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(tabControl.SelectedIndex), @"Invalid switch value");
                }
            } ;

            // Undo and redo can change the mode as well: follow it with the tab. This does not push another action,
            // because SwitchOperationStatus does nothing when the mode already is the requested one.

            positionView.OperationStatusChanged += () =>
            {
                tabControl.SelectedIndex = (positionView.OperationStatus == PositionView.OperationStatusEnum.Editing) ? 1 : 0;
            } ;

            Content = tabControl;
        }

        #endregion
    }
}
