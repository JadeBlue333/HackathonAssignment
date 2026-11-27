mergeInto(LibraryManager.library, {
  DDaySetWebLanguage: function (english) {
    window.dispatchEvent(new CustomEvent("dday-language", { detail: english !== 0 }));
  }
});
