# Compression Benchmark
BenchmarkDotNet v0.14.0, Windows 10, AMD Ryzen 7 3800X, 1 CPU, 16 logical and 8 physical cores. NET SDK 8.0.400

| Method     | Algorithm | Quality | Mean        | Error     | StdDev    | Median      | MB/s         | Ratio    | Gen0    | Allocated |
|----------- |---------- |-------- |------------:|----------:|----------:|------------:|-------------:|---------:|--------:|----------:|
| Compress   | LZShrek   | 0       |  4,073.3 us |  37.01 us |  34.62 us |  4,091.0 us |  245,54 MB/s |  20,36 % |       - |     307 B |
| Decompress | LZShrek   | 0       |  1,760.5 us |  18.38 us |  17.20 us |  1,754.9 us |  568,09 MB/s |        - |       - |     120 B |
| Compress   | LZShrek   | 15      |  7,922.9 us | 150.29 us | 205.72 us |  7,849.0 us |  126,24 MB/s |  19,57 % |       - |     307 B |
| Decompress | LZShrek   | 15      |    984.2 us |  13.90 us |  12.32 us |    982.6 us | 1016,21 MB/s |        - |       - |     120 B |
| Compress   | CRILAYLA  | 0       |  5,349.3 us |  24.45 us |  20.42 us |  5,348.7 us |  186,97 MB/s |  24,09 % |       - |     219 B |
| Decompress | CRILAYLA  | 0       |  2,384.1 us |  28.72 us |  25.46 us |  2,374.4 us |  419,51 MB/s |        - |       - |      64 B |
| Compress   | CRILAYLA  | 15      |  7,734.0 us | 148.93 us | 182.91 us |  7,709.9 us |  129,32 MB/s |  12,07 % |       - |     219 B |
| Decompress | CRILAYLA  | 15      |  1,874.6 us |  21.79 us |  20.38 us |  1,864.8 us |  533,53 MB/s |        - |       - |      64 B |
| Compress   | LZ02      | 0       |  3,980.3 us |  28.54 us |  25.30 us |  3,985.9 us |  251,28 MB/s |  19,14 % |       - |     339 B |
| Decompress | LZ02      | 0       |  2,032.5 us |  18.25 us |  17.07 us |  2,024.7 us |  492,07 MB/s |        - |       - |     146 B |
| Compress   | LZ02      | 15      | 11,394.0 us | 106.65 us |  89.05 us | 11,413.3 us |   87,78 MB/s |  16,11 % |       - |     342 B |
| Decompress | LZ02      | 15      |  1,195.8 us |  11.21 us |  10.49 us |  1,200.6 us |  836,37 MB/s |        - |       - |     145 B |
| Compress   | FastLZ    | 0       |  3,611.2 us |  12.08 us |  10.71 us |  3,609.6 us |  276,96 MB/s |  15,86 % |       - |     186 B |
| Decompress | FastLZ    | 0       |  1,786.8 us |   3.53 us |   3.30 us |  1,787.7 us |  559,74 MB/s |        - |       - |     120 B |
| Compress   | FastLZ    | 15      | 11,825.5 us | 236.12 us | 262.45 us | 11,671.1 us |   84,57 MB/s |  13,80 % |       - |     190 B |
| Decompress | FastLZ    | 15      |    803.2 us |   2.71 us |   2.54 us |    803.5 us | 1245,18 MB/s |        - |       - |     120 B |
| Compress   | LZ4Legacy | 0       |  3,916.9 us |  24.38 us |  22.80 us |  3,919.8 us |  255,34 MB/s |  16,75 % |       - |     306 B |
| Decompress | LZ4Legacy | 0       |  1,371.8 us |  17.14 us |  16.04 us |  1,363.2 us |  729,08 MB/s |        - |       - |     120 B |
| Compress   | LZ4Legacy | 15      |  9,613.6 us |  39.62 us |  33.09 us |  9,615.8 us |  104,03 MB/s |  10,35 % |       - |     310 B |
| Decompress | LZ4Legacy | 15      |    490.4 us |   1.38 us |   1.22 us |    490.2 us | 2039,32 MB/s |        - |       - |     120 B |
| Compress   | LZO       | 0       |  3,500.1 us |  12.21 us |  10.83 us |  3,501.9 us |  285,74 MB/s |  15,42 % |       - |     218 B |
| Decompress | LZO       | 0       |  1,632.0 us |   4.93 us |   4.61 us |  1,631.6 us |  612,85 MB/s |        - |       - |     120 B |
| Compress   | LZO       | 15      |  9,199.6 us | 130.47 us | 101.86 us |  9,244.4 us |  108,72 MB/s |  11,03 % |       - |     222 B |
| Decompress | LZO       | 15      |    719.4 us |   6.58 us |   6.15 us |    721.1 us | 1390,24 MB/s |        - |       - |     120 B |
| Compress   | LZSS      | 0       |  5,915.1 us |   7.83 us |   6.54 us |  5,916.5 us |  169,08 MB/s |  25,26 % |       - |     427 B |
| Decompress | LZSS      | 0       |  2,800.2 us |  23.06 us |  20.44 us |  2,807.5 us |  357,16 MB/s |        - |       - |     120 B |
| Compress   | LZSS      | 15      |  8,571.7 us | 168.02 us | 256.58 us |  8,583.9 us |  116,68 MB/s |  22,50 % |       - |     430 B |
| Decompress | LZSS      | 15      |  2,787.4 us |   5.42 us |   4.53 us |  2,787.5 us |  358,81 MB/s |        - |       - |     120 B |
| Compress   | RefPack   | 0       |  3,744.2 us |  14.25 us |  12.64 us |  3,742.2 us |  267,12 MB/s |  16,65 % |       - |     218 B |
| Decompress | RefPack   | 0       |  1,798.1 us |   5.84 us |   4.88 us |  1,798.6 us |  556,23 MB/s |        - |       - |     120 B |
| Compress   | RefPack   | 15      | 14,450.4 us | 198.68 us | 176.13 us | 14,444.9 us |   69,21 MB/s |  11,20 % |       - |     229 B |
| Decompress | RefPack   | 15      |    621.5 us |   5.04 us |   4.71 us |    622.9 us | 1609,26 MB/s |        - |       - |     120 B |
| Compress   | CLZ0      | 0       |  5,545.3 us |  57.72 us |  51.16 us |  5,569.4 us |  180,36 MB/s |  25,26 % |       - |     339 B |
| Decompress | CLZ0      | 0       |  2,348.7 us |  25.85 us |  24.18 us |  2,355.9 us |  425,82 MB/s |        - |       - |     120 B |
| Compress   | CLZ0      | 15      |  8,457.8 us | 167.96 us | 271.23 us |  8,542.3 us |  118,25 MB/s |  22,50 % |       - |     339 B |
| Decompress | CLZ0      | 15      |  2,333.2 us |  30.48 us |  28.52 us |  2,345.3 us |  428,66 MB/s |        - |       - |     120 B |
| Compress   | BLZ       | 0       |  4,650.2 us |  45.49 us |  42.55 us |  4,669.3 us |  215,07 MB/s |  33,52 % |       - |     219 B |
| Decompress | BLZ       | 0       |  1,258.2 us |   5.52 us |   5.16 us |  1,259.7 us |  794,91 MB/s |        - |       - |      64 B |
| Compress   | BLZ       | 15      |  7,157.9 us | 142.57 us | 208.98 us |  7,123.2 us |  139,73 MB/s |  22,52 % |       - |     219 B |
| Decompress | BLZ       | 15      |  1,298.3 us |  22.95 us |  21.47 us |  1,292.5 us |  770,34 MB/s |        - |       - |      64 B |
| Compress   | HUF20     | 0       | 14,545.7 us |  49.16 us |  45.98 us | 14,536.4 us |   68,76 MB/s |  45,62 % | 31.2500 |  373699 B |
| Decompress | HUF20     | 0       |  8,890.2 us | 177.75 us | 397.56 us |  8,828.8 us |  112,50 MB/s |        - |       - |      91 B |
| Compress   | HUF20     | 15      | 14,295.5 us | 125.05 us | 116.97 us | 14,270.5 us |   69,96 MB/s |  45,62 % | 31.2500 |  373699 B |
| Decompress | HUF20     | 15      |  9,171.6 us | 182.42 us | 422.79 us |  9,379.8 us |  109,05 MB/s |        - |       - |      94 B |
| Compress   | LZ10      | 0       |  5,103.0 us |  48.85 us |  45.69 us |  5,104.1 us |  195,99 MB/s |  25,27 % |       - |     339 B |
| Decompress | LZ10      | 0       |  2,400.2 us |   8.98 us |   7.50 us |  2,399.4 us |  416,69 MB/s |        - |       - |     120 B |
| Compress   | LZ10      | 15      |  8,112.9 us | 159.59 us | 213.04 us |  8,162.7 us |  123,28 MB/s |  22,50 % |       - |     342 B |
| Decompress | LZ10      | 15      |  2,362.4 us |   7.78 us |   7.28 us |  2,365.9 us |  423,36 MB/s |        - |       - |     120 B |
| Compress   | LZ11      | 0       |  4,229.8 us |  40.83 us |  38.19 us |  4,240.1 us |  236,45 MB/s |  17,16 % |       - |     339 B |
| Decompress | LZ11      | 0       |  1,858.0 us |   7.98 us |   7.46 us |  1,858.4 us |  538,30 MB/s |        - |       - |     120 B |
| Compress   | LZ11      | 15      |  6,869.1 us | 135.56 us | 308.73 us |  6,792.1 us |  145,60 MB/s |  13,87 % |       - |     339 B |
| Decompress | LZ11      | 15      |  1,026.7 us |  13.51 us |  12.64 us |  1,031.0 us |  974,09 MB/s |        - |       - |     120 B |
| Compress   | LZ40      | 0       |  4,317.6 us |  40.13 us |  37.54 us |  4,313.0 us |  231,64 MB/s |  17,16 % |       - |     427 B |
| Decompress | LZ40      | 0       |  1,961.9 us |  25.56 us |  22.66 us |  1,968.5 us |  509,80 MB/s |        - |       - |     120 B |
| Compress   | LZ40      | 15      |  6,723.1 us | 131.96 us | 216.81 us |  6,698.2 us |  148,76 MB/s |  13,87 % |       - |     427 B |
| Decompress | LZ40      | 15      |  1,144.2 us |   4.07 us |   3.61 us |  1,143.7 us |  874,11 MB/s |        - |       - |     120 B |
| Compress   | MIO0      | 0       |  5,107.4 us |  45.14 us |  42.22 us |  5,092.9 us |  195,82 MB/s |  25,26 % |       - |     531 B |
| Decompress | MIO0      | 0       |  2,442.1 us |  46.36 us |  45.53 us |  2,436.4 us |  409,55 MB/s |        - |       - |     120 B |
| Compress   | MIO0      | 15      |  8,146.0 us | 161.95 us | 341.60 us |  8,142.0 us |  122,78 MB/s |  22,50 % |       - |     534 B |
| Decompress | MIO0      | 15      |  2,381.9 us |  26.34 us |  24.64 us |  2,386.3 us |  419,89 MB/s |        - |       - |     120 B |
| Compress   | RLE30     | 0       |  2,035.1 us |  21.53 us |  19.08 us |  2,030.0 us |  491,43 MB/s | 100,58 % |       - |      90 B |
| Decompress | RLE30     | 0       |    711.9 us |   6.34 us |   5.93 us |    712.0 us | 1404,86 MB/s |        - |       - |      64 B |
| Compress   | RLE30     | 15      |  1,964.6 us |  18.18 us |  17.01 us |  1,957.2 us |  509,09 MB/s | 100,58 % |       - |      90 B |
| Decompress | RLE30     | 15      |    699.3 us |   8.92 us |   8.34 us |    697.7 us | 1430,16 MB/s |        - |       - |      64 B |
| Compress   | Yay0      | 0       |  4,822.1 us |  75.63 us |  70.75 us |  4,851.2 us |  207,41 MB/s |  17,51 % |       - |     531 B |
| Decompress | Yay0      | 0       |  2,133.1 us |  17.83 us |  16.68 us |  2,136.1 us |  468,86 MB/s |        - |       - |     432 B |
| Compress   | Yay0      | 15      | 11,033.2 us | 219.69 us | 261.53 us | 11,077.8 us |   90,65 MB/s |  14,61 % |       - |     534 B |
| Decompress | Yay0      | 15      |  1,264.4 us |   9.33 us |   8.73 us |  1,262.2 us |  791,03 MB/s |        - |       - |     432 B |
| Compress   | Yaz0      | 0       |  4,844.7 us |  85.54 us |  80.01 us |  4,817.2 us |  206,44 MB/s |  17,51 % |       - |     363 B |
| Decompress | Yaz0      | 0       |  2,030.0 us |  27.88 us |  26.08 us |  2,021.5 us |  492,68 MB/s |        - |       - |     192 B |
| Compress   | Yaz0      | 15      | 12,371.1 us | 241.38 us | 353.81 us | 12,504.1 us |   80,85 MB/s |  14,61 % |       - |     366 B |
| Decompress | Yaz0      | 15      |  1,110.7 us |  11.53 us |  10.79 us |  1,115.6 us |  900,50 MB/s |        - |       - |     192 B |
| Compress   | CNX2      | 0       |  4,090.1 us |  29.23 us |  27.34 us |  4,094.4 us |  244,53 MB/s |  25,90 % |       - |     363 B |
| Decompress | CNX2      | 0       |  2,407.0 us |  36.18 us |  33.84 us |  2,399.5 us |  415,51 MB/s |        - |       - |     152 B |
| Compress   | CNX2      | 15      |  6,317.5 us | 100.91 us | 103.62 us |  6,319.4 us |  158,31 MB/s |  24,33 % |       - |     363 B |
| Decompress | CNX2      | 15      |  2,234.8 us |  37.57 us |  33.30 us |  2,228.8 us |  447,54 MB/s |        - |       - |     152 B |
| Compress   | LZ00      | 0       |  5,754.0 us |  81.16 us |  75.91 us |  5,732.4 us |  173,82 MB/s |  25,27 % |       - |     467 B |
| Decompress | LZ00      | 0       |  3,635.2 us |  35.25 us |  32.97 us |  3,631.0 us |  275,13 MB/s |        - |       - |     200 B |
| Compress   | LZ00      | 15      |  8,650.8 us | 170.24 us | 196.05 us |  8,665.9 us |  115,61 MB/s |  22,51 % |       - |     470 B |
| Decompress | LZ00      | 15      |  3,780.6 us |  16.25 us |  13.57 us |  3,778.1 us |  264,54 MB/s |        - |       - |     200 B |
| Compress   | PRS       | 0       |  4,350.5 us |  34.33 us |  32.12 us |  4,355.5 us |  229,89 MB/s |  15,85 % |       - |     339 B |
| Decompress | PRS       | 0       |  2,224.4 us |  15.76 us |  12.31 us |  2,227.8 us |  449,62 MB/s |        - |       - |     120 B |
| Compress   | PRS       | 15      | 10,468.5 us | 107.34 us | 100.41 us | 10,450.6 us |   95,54 MB/s |  13,50 % |       - |     342 B |
| Decompress | PRS       | 15      |  1,145.7 us |  21.05 us |  19.69 us |  1,139.8 us |  872,98 MB/s |        - |       - |     120 B |
| Compress   | ALLZ      | 0       |  7,364.3 us |  71.11 us |  66.51 us |  7,372.4 us |  135,81 MB/s |  14,23 % |       - |     307 B |
| Decompress | ALLZ      | 0       |  4,737.9 us |  54.35 us |  50.84 us |  4,720.0 us |  211,09 MB/s |        - |       - |     112 B |
| Compress   | ALLZ      | 15      | 20,197.1 us | 205.04 us | 181.76 us | 20,216.8 us |   49,52 MB/s |  10,04 % |       - |     317 B |
| Decompress | ALLZ      | 15      |  3,853.4 us |   8.12 us |   6.78 us |  3,851.3 us |  259,55 MB/s |        - |       - |     112 B |
| Compress   | CNS       | 0       |  3,008.7 us |  26.53 us |  23.52 us |  3,016.6 us |  332,42 MB/s |  26,16 % |       - |     338 B |
| Decompress | CNS       | 0       |  1,623.4 us |  13.76 us |  12.20 us |  1,626.9 us |  616,09 MB/s |        - |       - |     152 B |
| Compress   | CNS       | 15      |  8,000.7 us | 158.28 us | 289.43 us |  7,902.2 us |  125,01 MB/s |  26,12 % |       - |     339 B |
| Decompress | CNS       | 15      |  1,902.6 us |   3.32 us |   3.11 us |  1,903.2 us |  525,67 MB/s |        - |       - |     152 B |
| Compress   | HWGZ      | 0       |    200.3 us |   0.38 us |   0.35 us |    200.3 us | 4993,82 MB/s | 100,22 % |  0.4883 |    4624 B |
| Decompress | HWGZ      | 0       |    144.4 us |   1.02 us |   0.96 us |    144.7 us | 6928,32 MB/s |        - |  0.7324 |    6320 B |
| Compress   | HWGZ      | 15      |  6,438.0 us |  13.06 us |  12.22 us |  6,437.2 us |  155,35 MB/s |  10,95 % |       - |    4627 B |
| Decompress | HWGZ      | 15      |    599.8 us |   2.32 us |   2.06 us |    599.9 us | 1667,55 MB/s |        - |       - |    6320 B |
| Compress   | WFLZ      | 0       |  3,325.6 us |  43.05 us |  38.16 us |  3,337.8 us |  300,74 MB/s |  19,48 % |       - |     314 B |
| Decompress | WFLZ      | 0       |  1,594.7 us |   9.69 us |   9.06 us |  1,599.1 us |  627,16 MB/s |        - |       - |     120 B |
| Compress   | WFLZ      | 15      | 11,208.7 us | 114.94 us | 101.89 us | 11,206.0 us |   89,23 MB/s |  13,71 % |       - |     318 B |
| Decompress | WFLZ      | 15      |    500.3 us |   1.20 us |   1.12 us |    500.4 us | 1999,09 MB/s |        - |       - |     120 B |

## Library Comparison

### Lz4
Comparison with [K4os.Compression.LZ4](https://www.nuget.org/packages/K4os.Compression.LZ4/) (v1.3.10)

| Method                           | Mean        | Error     | StdDev    | Median      | MB/s         | Ratio   | Allocated |
|--------------------------------- |------------:|----------:|----------:|------------:|-------------:|--------:|----------:|
| 'Compress: AuroraLib (Fastest)'  |  3,190.2 us |  42.80 us |  40.03 us |  3,166.6 us |  313,50 MB/s | 16,75 % |     128 B |
| 'Compress: AuroraLib (Balanced)' |  6,664.3 us |  50.13 us |  41.86 us |  6,650.4 us |  150,07 MB/s | 12,03 % |     128 B |
| 'Compress: AuroraLib (Maximum)'  |  9,341.2 us | 178.55 us | 288.32 us |  9,181.0 us |  107,07 MB/s | 10,35 % |     128 B |
| 'Decompress: AuroraLib'          |    442.5 us |   5.58 us |   5.22 us |    442.9 us | 2260,01 MB/s |       - |     144 B |
| 'Compress: K4os (L00_FAST)'      |    756.6 us |   1.74 us |   1.63 us |    756.0 us | 1321,98 MB/s | 15,94 % |         - |
| 'Compress: K4os (L10_OPT)'       | 12,358.1 us |  86.81 us |  81.21 us | 12,388.3 us |   80,93 MB/s |  9,99 % |         - |
| 'Compress: K4os (L12_MAX)'       | 30,240.8 us | 241.72 us | 201.85 us | 30,114.3 us |   33,07 MB/s |  9,96 % |         - |
| 'Decompress: K4os'               |    124.8 us |   1.93 us |   1.80 us |    125.6 us | 8013,57 MB/s |       - |         - |

### Yaz0
Comparison with [CsYaz0](https://github.com/EPD-Libraries/cs-yaz0) (v1.0.2)

| Method                           | Mean      | Error     | StdDev    | MB/s        | Ratio   | Allocated |
|--------------------------------- |----------:|----------:|----------:|------------:|--------:|----------:|
| 'Compress: AuroraLib (Fastest)'  |  4.372 ms | 0.0360 ms | 0.0337 ms | 228,75 MB/s | 17,51 % |     272 B |
| 'Compress: AuroraLib (Maximum)'  | 11.334 ms | 0.2221 ms | 0.2809 ms |  88,24 MB/s | 14,61 % |     272 B |
| 'Decompress: AuroraLib'          |  1.226 ms | 0.0091 ms | 0.0085 ms | 815,79 MB/s |       - |     216 B |
| 'Compress: CsYaz0 (Fastest (0))' |  8.855 ms | 0.0992 ms | 0.0928 ms | 112,95 MB/s | 18,64 % |      36 B |
| 'Compress: CsYaz0 (Best (9))'    |  9.920 ms | 0.0763 ms | 0.0713 ms | 100,82 MB/s | 16,87 % |      36 B |
| 'Decompress: CsYaz0'             |  1.131 ms | 0.0084 ms | 0.0079 ms | 884,30 MB/s |       - |         - |

### Prs
Comparison with [prs_rs.Net.Sys](https://github.com/Sewer56/prs-rs) (v2.0.3)

| Method                          | Mean        | Error     | StdDev    | MB/s         | Ratio   | Allocated |
|-------------------------------- |------------:|----------:|----------:|-------------:|--------:|----------:|
| 'Compress: AuroraLib (Fastest)' |  4,147.0 us |  76.83 us |  71.87 us |  241,17 MB/s | 15,85 % |     248 B |
| 'Compress: AuroraLib (Maximum)' | 10,630.2 us | 160.71 us | 150.33 us |   94,08 MB/s | 13,50 % |     248 B |
| 'Decompress: AuroraLib'         |  1,363.6 us |   2.56 us |   2.40 us |  733,46 MB/s |       - |     144 B |
| 'Compress: prs-rs (Rust)'       | 10,960.9 us |  97.06 us |  90.79 us |   91,25 MB/s | 13,68 % |         - |
| 'Decompress: prs-rs (Rust)'     |    533.2 us |   4.38 us |   3.66 us | 1875,88 MB/s |       - |         - |