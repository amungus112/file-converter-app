using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using OfflinePreviewApp.Models;
using OfflinePreviewApp.ViewModels;

namespace OfflinePreviewApp.Controls
{
    public partial class PreviewPane : UserControl
    {
        private PreviewPaneViewModel? _viewModel;
        private DispatcherTimer? _clipTimer;
        private TimeSpan? _clipDuration;

        public PreviewPane()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
            Unloaded += (_, _) => StopPlayback();
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            }

            _viewModel = e.NewValue as PreviewPaneViewModel;

            if (_viewModel != null)
            {
                _viewModel.PropertyChanged += OnViewModelPropertyChanged;
            }

            UpdatePreviewMedia();
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PreviewPaneViewModel.CurrentResult))
            {
                Dispatcher.Invoke(UpdatePreviewMedia);
            }
        }

        private void UpdatePreviewMedia()
        {
            StopPlayback();

            var result = _viewModel?.CurrentResult;
            if (result == null)
            {
                return;
            }

            if (result.Kind == PreviewKind.MediaClip && !string.IsNullOrWhiteSpace(result.MediaPath))
            {
                _clipDuration = result.ClipDuration;
                MediaPreview.Position = TimeSpan.Zero;
                MediaPreview.Source = new Uri(result.MediaPath, UriKind.Absolute);
            }
            else
            {
                MediaPreview.Source = null;
            }
        }

        private void MediaPreview_MediaOpened(object sender, RoutedEventArgs e)
        {
            MediaPreview.Position = TimeSpan.Zero;
            MediaPreview.Play();

            if (_clipDuration is { } duration && duration > TimeSpan.Zero)
            {
                _clipTimer = new DispatcherTimer
                {
                    Interval = duration
                };
                _clipTimer.Tick += OnClipTimeout;
                _clipTimer.Start();
            }
        }

        private void MediaPreview_MediaEnded(object sender, RoutedEventArgs e)
        {
            StopPlayback();
        }

        private void OnClipTimeout(object? sender, EventArgs e)
        {
            StopPlayback();
        }

        private void StopPlayback()
        {
            if (_clipTimer != null)
            {
                _clipTimer.Tick -= OnClipTimeout;
                _clipTimer.Stop();
                _clipTimer = null;
            }

            _clipDuration = null;

            if (MediaPreview.Source != null)
            {
                MediaPreview.Stop();
                MediaPreview.Position = TimeSpan.Zero;
            }
        }
    }
}
