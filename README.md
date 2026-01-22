# 不動産情報ライブラリ

## **鑑定評価情報取得API**

下記URLが不動産情報ライブラリのリファレンスマニュアルです

<ins>https://www.reinfolib.mlit.go.jp/help/apiManual/</ins>

## 実行時の注意
下記修正すればとりあえず.csvファイルを取得できます。

1. appsetting.json内のAPIを修正
```
{
  "AppraisalReportInfoApp": {
    "BaseUrl": "https://www.reinfolib.mlit.go.jp/ex-api/external",
    "Headers": {
      "Accept": "application/json",
      "Acceept-Encoding": "gzip",
      "Ocp-Apim-Subscription-Key": "YOUR_API_KEY"
    }
  }
}
```

binとバッチファイルがあればとりあえず取得できます。
