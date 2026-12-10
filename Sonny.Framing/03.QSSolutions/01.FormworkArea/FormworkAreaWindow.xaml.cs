// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using System.Windows;
using System.Windows.Input;

namespace SonnyBIM
{
    public partial class FormworkAreaWindow : Window
    {
        private readonly FormworkAreaViewModel _viewModel;

        public FormworkAreaWindow(FormworkAreaViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            viewModel.MainWindow = this;
        }

        private void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConfirmAndClose();
            }
            else if (e.Key == Key.Escape)
            {
                DialogResult = false;
                Close();
            }
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            ConfirmAndClose();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ConfirmAndClose()
        {
            if (!_viewModel.IsCalculate && !_viewModel.IsCreateDirecShape)
            {
                string lang = LanguageData.GetLanguageSetting();
                string msg = BindingUtils.ChangeLanguage(lang,
                    "Vui lòng chọn ít nhất một chế độ: Tính diện tích Ván khuôn hoặc Diễn họa Ván khuôn 3D.",
                    "Please check at least one option: Calculate Formwork Area or Create Formwork Shape.");
                System.Windows.MessageBox.Show(msg, SonnyBIMConstraint.MessageBoxCaption, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _viewModel.SaveSetting();
            DialogResult = true;
            Close();
        }
    }
}
