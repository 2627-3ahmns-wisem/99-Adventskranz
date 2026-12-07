mergeInto(LibraryManager.library, {
    AdventGetLocalDate: function () {
        var date = new Date();
        return date.getFullYear() * 10000
            + (date.getMonth() + 1) * 100
            + date.getDate();
    }
});
