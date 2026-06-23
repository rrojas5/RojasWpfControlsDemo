// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasWpfControlsDemo
// File: MainWindow.xaml.cs
// Purpose: Demonstrates a WPF form with controls,
// ListBox, ItemsSource, and a Student class.
// =======================================================

using System;
using System.Collections.Generic;
using System.Windows;

namespace RojasWpfControlsDemo
{
    public partial class MainWindow : Window
    {
        private List<Assignment> tempScores = new List<Assignment>();

        public MainWindow()
        {
            InitializeComponent();

            // Use ItemsSource to connect the ListBox to the list.
            lbScores.ItemsSource = tempScores;
        }

        private void btnAddScore_Click(object sender, RoutedEventArgs e)
        {
            Assignment assign = new Assignment();

            assign.Title = txbTitle.Text;

            int score;

            if (!int.TryParse(txbScore.Text, out score))
            {
                MessageBox.Show("Please enter a valid numeric score.");
                return;
            }

            try
            {
                assign.Score = score;
                tempScores.Add(assign);

                // Refresh the ListBox so the new Assignment appears.
                lbScores.Items.Refresh();

                txbTitle.Clear();
                txbScore.Clear();
                txbTitle.Focus();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            Student st = new Student();

            st.FirstName = txbFirstName.Text;
            st.LastName = txbLastName.Text;
            st.StudentNumber = txbStudentNum.Text;
            st.Major = txbMajor.Text;

            st.Scores = tempScores;

            txbResults.Text = st.ToString();
        }
    }
}