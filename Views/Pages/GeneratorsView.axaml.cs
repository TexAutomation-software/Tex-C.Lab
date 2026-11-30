using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;
using System.Text;
using Avalonia.Platform.Storage;
using System;
using PCRA.ViewModels.Pages;

namespace PCRA.Views.Pages;

public partial class GeneratorsView : UserControl
{
    public GeneratorsView()
    {
        InitializeComponent();
    }

    private async void BrowseCardPars_Click(
        object? sender,
        RoutedEventArgs e)
    {
        var files =
            await TopLevel.GetTopLevel(this)!
            .StorageProvider
            .OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Select CardPars File",
                    AllowMultiple = false
                });

        if (files.Count > 0 &&
            DataContext is GeneratorsViewModel vm)
        {
            vm.CardParsFile =
                files[0].Path.LocalPath;
        }
    }

    private async void BrowseChecksum_Click(
        object? sender,
        RoutedEventArgs e)
    {
        var files =
            await TopLevel.GetTopLevel(this)!
            .StorageProvider
            .OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Select BIN File",
                    AllowMultiple = false
                });

        if (files.Count > 0 && 
            DataContext is GeneratorsViewModel vm)
        {
            ChecksumFileBox.Text =
                files[0].Path.LocalPath;
        }
    }

    private bool _formattingMacAddress;

    private void MacAddressTextBox_TextChanged(
        object? sender,
        Avalonia.Controls.TextChangedEventArgs e)
    {
        if (_formattingMacAddress || sender is not TextBox textBox)
            return;

        string current = textBox.Text ?? string.Empty;
        int oldCaret = textBox.CaretIndex;
        int hexCharactersBeforeCaret = current
            .Take(Math.Clamp(oldCaret, 0, current.Length))
            .Count(Uri.IsHexDigit);

        // Accept only hexadecimal digits and separators. All other input,
        // including pasted characters, is discarded.
        string hex = new string(current
            .Where(Uri.IsHexDigit)
            .Take(12)
            .Select(char.ToUpperInvariant)
            .ToArray());

        var formatted = new StringBuilder();
        for (int i = 0; i < hex.Length; i++)
        {
            if (i > 0 && i % 2 == 0)
                formatted.Append(':');

            formatted.Append(hex[i]);
        }

        // Add the next separator immediately after each completed byte,
        // except after the final byte of a complete MAC address.
        if (hex.Length > 0 && hex.Length < 12 && hex.Length % 2 == 0)
            formatted.Append(':');

        string normalized = formatted.ToString();

        if (current == normalized)
            return;

        int newCaret = Math.Min(
            hexCharactersBeforeCaret + (hexCharactersBeforeCaret / 2),
            normalized.Length);

        _formattingMacAddress = true;
        try
        {
            textBox.Text = normalized;
            textBox.CaretIndex = newCaret;
        }
        finally
        {
            _formattingMacAddress = false;
        }
    }
}