// Y6 - Chay song song theo lop test (fixture): cac lop chay cung luc, cac ca trong cung mot lop van chay lan luot.
// Moi lop co driver rieng (field thuong trong BaseTest) nen khong dung chung trinh duyet.
[assembly: Parallelizable(ParallelScope.Fixtures)]

// So luong toi da cung luc. De 2 vi hosting cua web cham, mo nhieu Chrome cung luc de bi het thoi gian cho.
[assembly: LevelOfParallelism(2)]
