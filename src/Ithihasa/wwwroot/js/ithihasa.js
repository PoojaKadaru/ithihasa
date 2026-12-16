window.ithihasa = {
  _utterance: null,
  _owner: null,

  speak(text, dotnetRef) {
    if (!('speechSynthesis' in window)) {
      alert('Sorry, this browser cannot read text aloud.');
      return false;
    }
    this.stopSpeaking();
    const u = new SpeechSynthesisUtterance(text);
    const voices = speechSynthesis.getVoices();
    const indian = voices.find(v => v.lang === 'en-IN') || voices.find(v => v.lang && v.lang.startsWith('en'));
    if (indian) u.voice = indian;
    u.rate = 0.95;
    u.onend = u.onerror = () => {
      if (this._utterance === u) {
        this._utterance = null;
        const owner = this._owner;
        this._owner = null;
        owner && owner.invokeMethodAsync('SpeechEnded').catch(() => {});
      }
    };
    this._utterance = u;
    this._owner = dotnetRef;
    speechSynthesis.speak(u);
    return true;
  },

  stopSpeaking() {
    const owner = this._owner;
    this._utterance = null;
    this._owner = null;
    if ('speechSynthesis' in window) speechSynthesis.cancel();
    owner && owner.invokeMethodAsync('SpeechEnded').catch(() => {});
  },

  async share(title, text) {
    try {
      if (navigator.share) { await navigator.share({ title, text }); return true; }
    } catch { return true; }
    try { await navigator.clipboard.writeText(text); } catch { }
    return false;
  }
};
