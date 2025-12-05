# Changelog

## 0.4.0 (2025-12-05)

Full Changelog: [v0.3.0...v0.4.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.3.0...v0.4.0)

### ⚠ BREAKING CHANGES

* **client:** use readonly types for properties

### Features

* **api:** manual updates ([24da656](https://github.com/recursecenter/recurse-sdk-csharp/commit/24da656d19ac45bed6da995497e1c65c21b0e3b3))
* **client:** add x-stainless-retry-count ([a951383](https://github.com/recursecenter/recurse-sdk-csharp/commit/a951383d8d7c7bdf5de7e22ff3266a2bfdd00878))
* **client:** improve csproj ([cd93e22](https://github.com/recursecenter/recurse-sdk-csharp/commit/cd93e22be645ffec83b5c467790d23039c0ad4ee))
* **client:** support .NET Standard 2.0 ([32c5686](https://github.com/recursecenter/recurse-sdk-csharp/commit/32c5686d69db679267ef3df788f089d2f220761c))
* **internal:** add additional object tests ([8e6f161](https://github.com/recursecenter/recurse-sdk-csharp/commit/8e6f161898bf12fa0bc39817b42fee06190f7e47))


### Bug Fixes

* **client:** check response status when `MaxRetries = 0` ([4d05da1](https://github.com/recursecenter/recurse-sdk-csharp/commit/4d05da1b9106a9adaa0c18a7b1bd344e46e4d658))
* **client:** handling of null value type ([6b82104](https://github.com/recursecenter/recurse-sdk-csharp/commit/6b821040016e45ec8991d1d56c1689a134dc9d26))
* **client:** support patch properly on .net standard 2.0 ([96816be](https://github.com/recursecenter/recurse-sdk-csharp/commit/96816beab09968622f1cc202cd4f8e97d6014411))
* **client:** use `JsonElement` in more places ([b406bdd](https://github.com/recursecenter/recurse-sdk-csharp/commit/b406bdd3ea9a92b82c1469bd8405b8849da5d6d5))
* **client:** use readonly types for properties ([03df116](https://github.com/recursecenter/recurse-sdk-csharp/commit/03df1162270622985020947f631ebb0e56aca8f0))
* **client:** with expressions for models ([b01b071](https://github.com/recursecenter/recurse-sdk-csharp/commit/b01b07100fda711c46f044b9e9f3ddd90ac85bb4))
* **internal:** running net462 tests on ci ([154d1bf](https://github.com/recursecenter/recurse-sdk-csharp/commit/154d1bfd59a80d3c247d51cef6bdb26a59c25283))


### Performance Improvements

* **client:** use async deserialization in `HttpResponse` ([b51130f](https://github.com/recursecenter/recurse-sdk-csharp/commit/b51130f53636f01352460703621d2735140b5863))


### Chores

* **internal:** equality and more unit tests ([ede8cbc](https://github.com/recursecenter/recurse-sdk-csharp/commit/ede8cbc8161dab84b2f176402d04872d85df94f0))
* **internal:** remove redundant keyword ([8dcfe52](https://github.com/recursecenter/recurse-sdk-csharp/commit/8dcfe529d51c0a47a6cd771a9f2dd212a37f99a7))
* **internal:** suppress diagnostic for .netstandard2.0 ([4f13da1](https://github.com/recursecenter/recurse-sdk-csharp/commit/4f13da18ce48522cfa652f40a9bbd263ea3596c9))
* **internal:** update csproj formatting ([a4a4eba](https://github.com/recursecenter/recurse-sdk-csharp/commit/a4a4ebae42316d459c65d386a7cd56d112b52616))


### Documentation

* add more comments ([7164a38](https://github.com/recursecenter/recurse-sdk-csharp/commit/7164a38f8eea114851295fa5e15294947d710e10))
* add more comments ([f3d08a7](https://github.com/recursecenter/recurse-sdk-csharp/commit/f3d08a73eb3fc4a3259712c04c2a7bcbeed98121))


### Refactors

* **internal:** share get/set logic ([6b82104](https://github.com/recursecenter/recurse-sdk-csharp/commit/6b821040016e45ec8991d1d56c1689a134dc9d26))

## 0.3.0 (2025-11-19)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.2.0...v0.3.0)

### ⚠ BREAKING CHANGES

* **client:** use `DateTimeOffset` instead of `DateTime`

### Features

* **client:** add `HttpResponse.ReadAsStream` method ([c899c08](https://github.com/recursecenter/recurse-sdk-csharp/commit/c899c08a7453852dc863e313aa165195efbc18d4))


### Bug Fixes

* **client:** use `DateTimeOffset` instead of `DateTime` ([7b9badd](https://github.com/recursecenter/recurse-sdk-csharp/commit/7b9badd21f0f24cadffed7e486339d1b927d2629))


### Chores

* **client:** deprecate some symbols ([0d11025](https://github.com/recursecenter/recurse-sdk-csharp/commit/0d11025e3f985cfe3dcac48adde5004101ab5bff))
* **internal:** codegen related update ([55dfa89](https://github.com/recursecenter/recurse-sdk-csharp/commit/55dfa891f8e079f31ea2cc485a43be6bdeade10a))
* **internal:** update release please config ([b7e6da4](https://github.com/recursecenter/recurse-sdk-csharp/commit/b7e6da47eebd732c5c65824416ef77027da4d814))


### Documentation

* **internal:** add warning about implementing interface ([45f1e02](https://github.com/recursecenter/recurse-sdk-csharp/commit/45f1e021643226b29ce31074724ef57d58106c1b))


### Refactors

* **client:** make unknown variants implicit ([2d520be](https://github.com/recursecenter/recurse-sdk-csharp/commit/2d520bee8d2e593ce4387b8d73394e311b6d0cc3))
* **client:** move some defaults out of `ClientOptions` ([ef21492](https://github.com/recursecenter/recurse-sdk-csharp/commit/ef2149257997e60b791debcf505ce85396e3e822))

## 0.2.0 (2025-11-11)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.1.0...v0.2.0)

### ⚠ BREAKING CHANGES

* **client:** interpret null as omitted in some properties
* **client:** make models immutable

### Features

* **client:** add cancellation token support ([7983e40](https://github.com/recursecenter/recurse-sdk-csharp/commit/7983e40c65925f7d25f7587659fc729f8cfbc962))
* **client:** add response validation option ([731e271](https://github.com/recursecenter/recurse-sdk-csharp/commit/731e271f6b89160779a96c55a2752d8c1659109d))
* **client:** add retries support ([71bef43](https://github.com/recursecenter/recurse-sdk-csharp/commit/71bef4330ee152fba0f7738b0f527708bdf720b1))
* **client:** add some implicit operators ([79db15b](https://github.com/recursecenter/recurse-sdk-csharp/commit/79db15bd4d2e4e0228535b7a88a45628473fc611))
* **client:** add support for option modification ([58dbe6b](https://github.com/recursecenter/recurse-sdk-csharp/commit/58dbe6bdeb0029e51efb2c8de386cc3208035371))
* **client:** make models immutable ([059e562](https://github.com/recursecenter/recurse-sdk-csharp/commit/059e56243558720818a2856bfd70182bd4e546c3))
* **client:** refactor exceptions ([91e6e12](https://github.com/recursecenter/recurse-sdk-csharp/commit/91e6e122f038c5dcf363bbb4f094cfb119a9c475))
* **client:** refactor unions ([6b892d4](https://github.com/recursecenter/recurse-sdk-csharp/commit/6b892d470f68df7b36784bff893ac07d74216d32))
* **client:** send `User-Agent` header ([1003e6b](https://github.com/recursecenter/recurse-sdk-csharp/commit/1003e6b172daf4a3fc5d219790ae16e9967aac8c))
* **client:** send `X-Stainless-Arch` header ([8d40c56](https://github.com/recursecenter/recurse-sdk-csharp/commit/8d40c5685f9aac88419db831a170ab2cc9b3c278))
* **client:** send `X-Stainless-Lang` and `X-Stainless-OS` headers ([32c3f14](https://github.com/recursecenter/recurse-sdk-csharp/commit/32c3f149e06b75a8bef14ffe333c9d81c63764cd))
* **client:** send `X-Stainless-Package-Version` headers ([8b5abcd](https://github.com/recursecenter/recurse-sdk-csharp/commit/8b5abcde20cf76dff8a6037ef7315339240a3f6c))
* **client:** send `X-Stainless-Runtime` and `X-Stainless-Runtime-Version` ([d1d5ec1](https://github.com/recursecenter/recurse-sdk-csharp/commit/d1d5ec1e3bd950714a50598618d24b822b1e08e7))
* **client:** send `X-Stainless-Timeout` header ([dc6fee2](https://github.com/recursecenter/recurse-sdk-csharp/commit/dc6fee2535f2ce8a06c5b19b10ced01e5b13e1e8))
* **client:** support request timeout ([b270d47](https://github.com/recursecenter/recurse-sdk-csharp/commit/b270d4767f700726f03e6bb77fb828b37d525c87))
* **internal:** add dev container ([515c958](https://github.com/recursecenter/recurse-sdk-csharp/commit/515c95871a98027776c939c0d19c8301e12f8c18))


### Bug Fixes

* **client:** handle multiple auth options gracefully ([18b6e52](https://github.com/recursecenter/recurse-sdk-csharp/commit/18b6e529ddad2bf22192a7a377207b6e786b348c))
* **client:** interpret null as omitted in some properties ([8d84aac](https://github.com/recursecenter/recurse-sdk-csharp/commit/8d84aacf2e6928862407ca804bee281b6b93e39f))
* **internal:** minor bug fixes on model instantiation and union validation ([a7fe2b9](https://github.com/recursecenter/recurse-sdk-csharp/commit/a7fe2b9fd611b5bc7ad57bc38f42118359adf95d))
* **internal:** remove example csproj ([77eb4f2](https://github.com/recursecenter/recurse-sdk-csharp/commit/77eb4f2c6cf70b716fc3fb8443f92ab43b1a8c16))


### Performance Improvements

* **client:** optimize header creation ([6f1050e](https://github.com/recursecenter/recurse-sdk-csharp/commit/6f1050e869a7d0ad72f8a808c04a4c170453fa83))


### Chores

* **client:** simplify field validations ([731e271](https://github.com/recursecenter/recurse-sdk-csharp/commit/731e271f6b89160779a96c55a2752d8c1659109d))
* **internal:** add prism log file to gitignore ([343f2f2](https://github.com/recursecenter/recurse-sdk-csharp/commit/343f2f24de3bfcfe6fd00eb1202e383a07651556))
* **internal:** codegen related update ([94d314f](https://github.com/recursecenter/recurse-sdk-csharp/commit/94d314f3b41d1236d2792f7dc44b5ae9b0386c76))
* **internal:** codegen related update ([e9ac8a5](https://github.com/recursecenter/recurse-sdk-csharp/commit/e9ac8a51b64926a5370bc24ced613bffbff6ea59))
* **internal:** extract `ClientOptions` struct ([666ead0](https://github.com/recursecenter/recurse-sdk-csharp/commit/666ead09908053e3f2b9a1eb46248239aca865a8))
* **internal:** improve devcontainer ([7202cbd](https://github.com/recursecenter/recurse-sdk-csharp/commit/7202cbd0ae45d3237965444a1609fa8c55c48407))
* **internal:** minor improvements to csproj and gitignore ([9d6a35a](https://github.com/recursecenter/recurse-sdk-csharp/commit/9d6a35a981a6a69d2cc093ba28220ee9c20c8ca5))


### Documentation

* **client:** document `WithOptions` ([8bf8bb3](https://github.com/recursecenter/recurse-sdk-csharp/commit/8bf8bb33e0e10de68282b9caa93f47f1f5bfd173))
* **client:** document max retries ([bd9f35a](https://github.com/recursecenter/recurse-sdk-csharp/commit/bd9f35a0c37a83a3416cc17e648b6af114c2d217))
* **client:** document response validation ([41d652b](https://github.com/recursecenter/recurse-sdk-csharp/commit/41d652b992bc75af1ee7aa2ea80aa05d1a283ba8))
* **client:** document timeout option ([b553a3b](https://github.com/recursecenter/recurse-sdk-csharp/commit/b553a3be2f6c3c26ea9ffd180589e69b31af52c3))
* **client:** improve snippet formatting ([f40fc1a](https://github.com/recursecenter/recurse-sdk-csharp/commit/f40fc1a0be11a0ee348b5adca90b451e4f9e2423))
* **client:** separate comment content into paragraphs ([973f94f](https://github.com/recursecenter/recurse-sdk-csharp/commit/973f94f803464185d134aae4441eeff4f48c57eb))


### Refactors

* **client:** pass around `ClientOptions` instead of client ([7941df5](https://github.com/recursecenter/recurse-sdk-csharp/commit/7941df5b33e65df65205380a2ec9a850ca8c49e1))

## 0.1.0 (2025-09-09)

Full Changelog: [v0.0.1...v0.1.0](https://github.com/recursecenter/recurse-sdk-csharp/compare/v0.0.1...v0.1.0)

### Features

* **api:** update docs link ([541e86c](https://github.com/recursecenter/recurse-sdk-csharp/commit/541e86cde07b8e7e09d1e44ee3ac5759f5eaf18f))


### Chores

* configure new SDK language ([16c0697](https://github.com/recursecenter/recurse-sdk-csharp/commit/16c0697f1cf9e7d417906715fb97a10ade2d1731))
* update SDK settings ([6c4104f](https://github.com/recursecenter/recurse-sdk-csharp/commit/6c4104faf93eb5d5793f054ce853d674944a8801))
