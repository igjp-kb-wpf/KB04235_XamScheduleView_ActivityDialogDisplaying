# XamSchedule ダブルクリックした時間帯の情報を取得する。

XamScheduleView でダブルクリックした時間帯の情報 (オーナー、時間枠、予定) を取得するサンプルです。
`XamScheduleDataManager` の `ActivityDialogDisplaying` イベントのハンドラーで、`e.Activity` からオーナー、開始と終了の時刻、予定の ID と件名を取り出して表示します。ハンドラーで `e.Cancel = true` を設定すると、予定の編集ダイアログが開くのを抑止できます。

詳しい解説は、KB 記事「[XamSchedule ダブルクリックした時間帯の情報を取得する。](https://kb.jp.infragistics.com/?p=4235)」を参照してください。

## ポイント

- [MainWindow.xaml](KB4235-SampleApp1/MainWindow.xaml): `XamScheduleDataManager` の `ActivityDialogDisplaying` にハンドラーを登録しています。
- [MainWindow.xaml.cs](KB4235-SampleApp1/MainWindow.xaml.cs): `dataManager_ActivityDialogDisplaying` で情報を取り出し、ダイアログの表示を取り消しています。

## 実行方法

Visual Studio でソリューション `KB4235-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 20.1 のアセンブリ (`InfragisticsWPF4.*`) を参照します。作成時点の版のまま保存してあるため、実行には Infragistics WPF 20.1 のインストールが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
