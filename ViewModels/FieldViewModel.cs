using System.Diagnostics;
using Check.Models;

namespace Check.ViewModels
{
    internal class FieldViewModel : BaseViewModel
    {
        // The implementation of class FieldViewModel is completely determined by performance in both space and time.

        #region Enumerations

        internal enum FieldStatusEnum
        {
            Default           ,
            CanBeFrom         ,
            MouseOverCanBeFrom,
            CanBeTo           ,
            MouseOverCanBeTo  ,
            FromGiven         ,
            CanBeTaken        ,
            Editing           ,
            EditingMouseOver  ,
            EditingSelected
        }

        #endregion

        #region Constructors

        public FieldViewModel(PositionViewModel positionViewModel, int fieldIndex)
        {
            Debug.Assert(positionViewModel                  != null);
            Debug.Assert(positionViewModel.Position         != null);
            Debug.Assert(positionViewModel.Position._fields != null);

            Debug.Assert((fieldIndex >= 1) && (fieldIndex <= 50));

           _positionViewModel = positionViewModel;
           _fieldIndex        = fieldIndex;
        }

        #endregion

        #region Fields

        private readonly PositionViewModel _positionViewModel;
        private readonly int               _fieldIndex       ;

        #endregion

        #region Public properties

        public Field.FieldContentEnum FieldContent
        {
            get => (Field.FieldContentEnum) _positionViewModel.Position._fields[_fieldIndex]               ;
            set =>                    _positionViewModel.Position._fields[_fieldIndex] = (byte) value;
        }

        private FieldStatusEnum _fieldStatus = FieldStatusEnum.Default;
        public  FieldStatusEnum  FieldStatus
        {
            get => _fieldStatus;
            set
            {
                if (_fieldStatus != value)
                {
                    _fieldStatus  = value;

                    OnPropertyChanged();
                }
            }
        }

        #endregion

        #region Public methods

        public void ResetStatus()
        {
            FieldStatus = FieldStatusEnum.Default;

            Refresh();
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(FieldContent));
            OnPropertyChanged(nameof(FieldStatus ));
        }

        public void StartEditingMode()
        {
            FieldStatus = FieldStatusEnum.Editing;
        }

        #endregion
    }
}
