<!-- textlint-disable -->
<!-- prettier-ignore-start -->
<!-- markdownlint-disable MD024 -->
# Changelog

## [10.7.0](https://github.com/ssc-sp/datahub-portal/compare/v10.6.0...v10.7.0) (2026-12-25)


### Features

* Adding a script to automatically generate FSDH ER diagrams ([#2256](https://github.com/ssc-sp/datahub-portal/issues/2256)) ([b5bffd3](https://github.com/ssc-sp/datahub-portal/commit/b5bffd3ffd30dcaa0be37c5f36b2efeec9637295))
* Generate launch settings with Key Vault secrets ([#2258](https://github.com/ssc-sp/datahub-portal/issues/2258)) ([be919d9](https://github.com/ssc-sp/datahub-portal/commit/be919d96d1f4825517271130d5d314abf7845204))
* web apps get the workspace and database connection details as environment variables ([#2264](https://github.com/ssc-sp/datahub-portal/issues/2264)) ([dc25749](https://github.com/ssc-sp/datahub-portal/commit/dc25749a4776a9d3461af847fe0ce1d30276ca9f))


### Bug Fixes

* adding a tool from the Toolbox keeps the web app's settings ([#2266](https://github.com/ssc-sp/datahub-portal/issues/2266)) ([ead7e6b](https://github.com/ssc-sp/datahub-portal/commit/ead7e6be47f62dab5cf97a191a7285e4e4bb5f90))
* bcl version and available roles ([#2259](https://github.com/ssc-sp/datahub-portal/issues/2259)) ([6695c6c](https://github.com/ssc-sp/datahub-portal/commit/6695c6cd229cb2a0fdddf29d5689291b84c714c7))
* **deps:** update .net core & extensions ([#2252](https://github.com/ssc-sp/datahub-portal/issues/2252)) ([d8fa5fd](https://github.com/ssc-sp/datahub-portal/commit/d8fa5fd97ccac1f0c47e3088dbecbcc85c1bc51a))
* Improved error handling and tracking in CreateGraphUser and GCNotifyService ([#2262](https://github.com/ssc-sp/datahub-portal/issues/2262)) ([40358a4](https://github.com/ssc-sp/datahub-portal/commit/40358a43cd9ae7dd442f096deca7665c36112141))
* Resolve portal build failures after StyleCop upgrade ([#2257](https://github.com/ssc-sp/datahub-portal/issues/2257)) ([1a5c190](https://github.com/ssc-sp/datahub-portal/commit/1a5c190add641a37ccad8387b647f6556600e214))
* restrict Entra login to ".gc.ca" email addresses ([#2268](https://github.com/ssc-sp/datahub-portal/issues/2268)) ([f260e82](https://github.com/ssc-sp/datahub-portal/commit/f260e82a98898f87578007efa7384e273bee3931))


### Reverts

* Reverting GC email validation to validate .gc.ca email address only ([#2255](https://github.com/ssc-sp/datahub-portal/issues/2255)) ([ffe3255](https://github.com/ssc-sp/datahub-portal/commit/ffe32557500c6f584f2ca3b2ff771c29e7317e54))

## [10.6.0](https://github.com/ssc-sp/datahub-portal/compare/v10.5.1...v10.6.0) (2026-12-11)


### Features

* Adding an attestation users will have to sign to provision app service in a PB workspace ([#2242](https://github.com/ssc-sp/datahub-portal/issues/2242)) ([8042c35](https://github.com/ssc-sp/datahub-portal/commit/8042c35b1994e43a29543b6aa2f44cc0acfcda29))
* Adding new GC Notify emails and refactoring existing GC Notify features ([#2245](https://github.com/ssc-sp/datahub-portal/issues/2245)) ([165dcc9](https://github.com/ssc-sp/datahub-portal/commit/165dcc9236c171d43e14f07ffb52821bf43dfc31))
* apply same fonts as gcds to mudblazor ([#2237](https://github.com/ssc-sp/datahub-portal/issues/2237)) ([6409140](https://github.com/ssc-sp/datahub-portal/commit/6409140cf0ec0e73747b014fea6eba3fa7d39993))
* Enable per-workspace expiry for workspace roles ([#2247](https://github.com/ssc-sp/datahub-portal/issues/2247)) ([becb444](https://github.com/ssc-sp/datahub-portal/commit/becb444e861f23a9dcd9afb0d19e53e9e8739152))


### Bug Fixes

* run workspace web apps as a single container ([#2246](https://github.com/ssc-sp/datahub-portal/issues/2246)) ([c9e8aa4](https://github.com/ssc-sp/datahub-portal/commit/c9e8aa4ee850208f755d565ad8301d6506f50585))
* Swapping text + buttons to the "small" size in the dashboard cards ([#2240](https://github.com/ssc-sp/datahub-portal/issues/2240)) ([ea3fc05](https://github.com/ssc-sp/datahub-portal/commit/ea3fc052926a2be09a7c94725a53b8c4e1c8baf3))
* UI changes in the home page and workspace dashboard ([#2234](https://github.com/ssc-sp/datahub-portal/issues/2234)) ([f58db3b](https://github.com/ssc-sp/datahub-portal/commit/f58db3b94bc146775b50447a84c74e17a38e8859))
* Updating CODEOWNERS ([#2235](https://github.com/ssc-sp/datahub-portal/issues/2235)) ([fde6252](https://github.com/ssc-sp/datahub-portal/commit/fde62521e1c686e95809d0486bd02ae858583d12))
* web app environment variables reach the app, and images can come from a private registry ([#2248](https://github.com/ssc-sp/datahub-portal/issues/2248)) ([ad612ca](https://github.com/ssc-sp/datahub-portal/commit/ad612ca944215a275435a13f55feed03291ebd55))

## [10.5.1](https://github.com/ssc-sp/datahub-portal/compare/v10.5.0...v10.5.1) (2026-12-01)


### Bug Fixes

* Accessibility improvements to the Delete Workspace page ([#2223](https://github.com/ssc-sp/datahub-portal/issues/2223)) ([1e5f965](https://github.com/ssc-sp/datahub-portal/commit/1e5f965fa8a14f658de036af72a5df9cfd588081))
* Adding small explanations about activation code, activation URL, and invitation expiry for workspace leads ([#2232](https://github.com/ssc-sp/datahub-portal/issues/2232)) ([89618f2](https://github.com/ssc-sp/datahub-portal/commit/89618f21ca52e4002ba03f1675dc53ef985c4bb3))
* external user deactivation ([#2226](https://github.com/ssc-sp/datahub-portal/issues/2226)) ([8331b6f](https://github.com/ssc-sp/datahub-portal/commit/8331b6fb1c1dcd3d7f39af8c634b99ef189ced2e))
* fixed databricks URLs for new unity paths ([#2227](https://github.com/ssc-sp/datahub-portal/issues/2227)) ([05aeec3](https://github.com/ssc-sp/datahub-portal/commit/05aeec3b9cc3a1deb4fe3586ef2777bda7046343))
* improving visual consistency across workspace pages ([#2233](https://github.com/ssc-sp/datahub-portal/issues/2233)) ([ad51eda](https://github.com/ssc-sp/datahub-portal/commit/ad51eda83c5c13b10b48d3643fc375ad0205043b))
* put Workspace Leads in Databricks admins and Guests in project_guest ([#2231](https://github.com/ssc-sp/datahub-portal/issues/2231)) ([c81819f](https://github.com/ssc-sp/datahub-portal/commit/c81819fde04bffbbfcdfb4dc8acdac035681f961))
* Removing the View Workspace button from list of navigation actions if it's the only option ([#2224](https://github.com/ssc-sp/datahub-portal/issues/2224)) ([0dc10f2](https://github.com/ssc-sp/datahub-portal/commit/0dc10f27fac3d15d4296723b898b5c2b40cb7b70))
* Resource Provisioner finds Postgres templates under their renamed folders ([#2225](https://github.com/ssc-sp/datahub-portal/issues/2225)) ([abd6da2](https://github.com/ssc-sp/datahub-portal/commit/abd6da24a1b480d19171cec83108d83699e8a129))
* sync Unity Catalog lead/user/guest group membership in Python function ([#2220](https://github.com/ssc-sp/datahub-portal/issues/2220)) ([7e42f80](https://github.com/ssc-sp/datahub-portal/commit/7e42f80b8dd7bf2757d5c5609b4c3bd50ff25051))

## [10.5.0](https://github.com/ssc-sp/datahub-portal/compare/v10.4.0...v10.5.0) (2026-11-26)


### Features

* add pipeline monitoring persistence foundation (AB[#4665](https://github.com/ssc-sp/datahub-portal/issues/4665)) ([#2198](https://github.com/ssc-sp/datahub-portal/issues/2198)) ([0ed3833](https://github.com/ssc-sp/datahub-portal/commit/0ed383371adfbba6cdc3e5d089a354eccd1aa9f9))
* Portal pipeline improvements ([#2168](https://github.com/ssc-sp/datahub-portal/issues/2168)) ([483fb04](https://github.com/ssc-sp/datahub-portal/commit/483fb0489daa43e7afa63f314bb8e74c912ee950))
* Protected B subscriptions for PB workspaces ([#2203](https://github.com/ssc-sp/datahub-portal/issues/2203)) ([7d7314d](https://github.com/ssc-sp/datahub-portal/commit/7d7314d992f31851b31d04cc4b30e1080224c9b6))
* Simplifying the invitation UI for GC users and aligning it with external users ([#2197](https://github.com/ssc-sp/datahub-portal/issues/2197)) ([89063dd](https://github.com/ssc-sp/datahub-portal/commit/89063dd99b74a94dd149bc5cd03c471a0c3658a3))


### Bug Fixes

* Adding a module version only upgrades workspaces when opted in ([#2202](https://github.com/ssc-sp/datahub-portal/issues/2202)) ([031f182](https://github.com/ssc-sp/datahub-portal/commit/031f182c66c7ecf397745eb486c416bc8d8e2cdf))
* Adding the ability for workspace leads to reactivate external users ([#2187](https://github.com/ssc-sp/datahub-portal/issues/2187)) ([52a18c7](https://github.com/ssc-sp/datahub-portal/commit/52a18c78036c318dac0a3d724c12c3ab2d4a8df5))
* bug fixes for subscription editor and workspace settings in PB ([#2207](https://github.com/ssc-sp/datahub-portal/issues/2207)) ([e089b2f](https://github.com/ssc-sp/datahub-portal/commit/e089b2fb300ecd9a34e880443ad9d74f66519be1))
* Deleting a workspace also deletes its leftover Databricks managed resource group ([#2206](https://github.com/ssc-sp/datahub-portal/issues/2206)) ([c5a0e4d](https://github.com/ssc-sp/datahub-portal/commit/c5a0e4db31c673fb8d32656e4556d3566c04f07a))
* **deps:** update .net core & extensions ([#2194](https://github.com/ssc-sp/datahub-portal/issues/2194)) ([25540c8](https://github.com/ssc-sp/datahub-portal/commit/25540c8fbdb83b4e2745cf73f2eccd07081e391c))
* **deps:** update masstransit ecosystem to 8.5.12 ([#2195](https://github.com/ssc-sp/datahub-portal/issues/2195)) ([53dc034](https://github.com/ssc-sp/datahub-portal/commit/53dc03493522231fdd2d794d7f6ad5070e68d34d))
* **deps:** update miscellaneous dependencies ([#2039](https://github.com/ssc-sp/datahub-portal/issues/2039)) ([7f0e96d](https://github.com/ssc-sp/datahub-portal/commit/7f0e96db615b6c8874e39ab8903ecb0800c2d193))
* fixed subscription source for storage sync and storage account permissions  ([#2205](https://github.com/ssc-sp/datahub-portal/issues/2205)) ([c28873c](https://github.com/ssc-sp/datahub-portal/commit/c28873ca1cb7e145ce440e5488394d71d202f2f5))
* Fixing a typo on the external users page ([#2217](https://github.com/ssc-sp/datahub-portal/issues/2217)) ([0fbaeef](https://github.com/ssc-sp/datahub-portal/commit/0fbaeefbc8e12b21ca54f6ad59daa32899f8063a))
* hide storage URL for Protected B workspaces ([#2215](https://github.com/ssc-sp/datahub-portal/issues/2215)) ([d46ba36](https://github.com/ssc-sp/datahub-portal/commit/d46ba36d933c8156c11646a4c5abcfadbdb7e367))
* missing reflection methods ([#2213](https://github.com/ssc-sp/datahub-portal/issues/2213)) ([8df8b62](https://github.com/ssc-sp/datahub-portal/commit/8df8b625d95a56eefd90cb2059c156aec7438e3d))
* Output handler marks Protected B workspace tools as deployed (AB[#5117](https://github.com/ssc-sp/datahub-portal/issues/5117)) ([#2201](https://github.com/ssc-sp/datahub-portal/issues/2201)) ([739c958](https://github.com/ssc-sp/datahub-portal/commit/739c9586913586a3eef56aed0433970d85d94064))
* Protected B workspace tools appear in the workspace sidebar and pages ([#2210](https://github.com/ssc-sp/datahub-portal/issues/2210)) ([2b473e2](https://github.com/ssc-sp/datahub-portal/commit/2b473e254922b670b41421f0a98527918f5a9a0c))
* Putting the invite new users description on a new line ([#2211](https://github.com/ssc-sp/datahub-portal/issues/2211)) ([f9d5c1f](https://github.com/ssc-sp/datahub-portal/commit/f9d5c1f9c697eed10ff3daad4d3ac715932e2267))
* python function did not assign contributor role correctly ([#2208](https://github.com/ssc-sp/datahub-portal/issues/2208)) ([b6b2638](https://github.com/ssc-sp/datahub-portal/commit/b6b2638bee6a71101e5716d9aa7a11366d459298))
* Resource Provisioner uses the workspace's module version tag instead of main  ([#2200](https://github.com/ssc-sp/datahub-portal/issues/2200)) ([161e8bd](https://github.com/ssc-sp/datahub-portal/commit/161e8bd62e743e463bb6799090a716e7e41d490e))
* Resource Provisioner uses the workspace's subscription instead of the configured one ([#2212](https://github.com/ssc-sp/datahub-portal/issues/2212)) ([a7c3437](https://github.com/ssc-sp/datahub-portal/commit/a7c3437fb56d017c277fec16890f51783cad68a5))
* Updating external users page formatting and language for GC users ([#2214](https://github.com/ssc-sp/datahub-portal/issues/2214)) ([15332bf](https://github.com/ssc-sp/datahub-portal/commit/15332bf60a35df4f90e371a88bf9eef212194cab))

## [10.4.0](https://github.com/ssc-sp/datahub-portal/compare/v10.3.0...v10.4.0) (2026-11-13)


### Features

* added logic to prevent PB projects to invite external users ([#2166](https://github.com/ssc-sp/datahub-portal/issues/2166)) ([f6c8b6e](https://github.com/ssc-sp/datahub-portal/commit/f6c8b6e7832a4d8b5d640eabed20e9b4d455e22b))
* added PB in version when using 'enhanced' modules ([#2181](https://github.com/ssc-sp/datahub-portal/issues/2181)) ([ece4ada](https://github.com/ssc-sp/datahub-portal/commit/ece4adaaf24b9ffc8c2316e0991313a98980053d))
* Making role changes nearly instantaneous ([#2173](https://github.com/ssc-sp/datahub-portal/issues/2173)) ([4143a4b](https://github.com/ssc-sp/datahub-portal/commit/4143a4b8f26184328dfc8464bc07dd4ccc7c9423))


### Bug Fixes

* Adding validation that emails are tied to real Entra accounts using the add user form ([#2178](https://github.com/ssc-sp/datahub-portal/issues/2178)) ([06d2d2a](https://github.com/ssc-sp/datahub-portal/commit/06d2d2a06981e2bfa0b57d859e6b349c6ad12eaa))
* Ensuring collaborators cannot toggle the data steward checkbox ([#2163](https://github.com/ssc-sp/datahub-portal/issues/2163)) ([2fba622](https://github.com/ssc-sp/datahub-portal/commit/2fba622c30058c7b423929f45aa3f6bfecf8b90e))
* Fixing a bug where the WorkspaceSidebar wrongly hides the workspace selector ([#2161](https://github.com/ssc-sp/datahub-portal/issues/2161)) ([99254bd](https://github.com/ssc-sp/datahub-portal/commit/99254bd3bdfe65a2d039bbc48870b8ea0dd370d6))
* Fixing a crash on the statistics page ([#2164](https://github.com/ssc-sp/datahub-portal/issues/2164)) ([5343ef0](https://github.com/ssc-sp/datahub-portal/commit/5343ef0865b27110427ed823c9bca3190d71d6e9))
* health check page improvements and fixes ([#2179](https://github.com/ssc-sp/datahub-portal/issues/2179)) ([dd6a904](https://github.com/ssc-sp/datahub-portal/commit/dd6a9042ca0c9124aeb676e0d7cab8464884c6f0))
* Hiding the Filters label if no filters are available ([#2172](https://github.com/ssc-sp/datahub-portal/issues/2172)) ([813f1d9](https://github.com/ssc-sp/datahub-portal/commit/813f1d958f67fedf2d24c4232c8eb5c6a3a21f60))
* improving written descriptions ([#2165](https://github.com/ssc-sp/datahub-portal/issues/2165)) ([63e142f](https://github.com/ssc-sp/datahub-portal/commit/63e142fbdac04f3003c9cff517c1c41f76059249))
* Protected B workspaces provision a single workspace template (AB[#4377](https://github.com/ssc-sp/datahub-portal/issues/4377)) ([#2167](https://github.com/ssc-sp/datahub-portal/issues/2167)) ([3808970](https://github.com/ssc-sp/datahub-portal/commit/3808970f16fd6781b9c2cd3a3978b527f4655acb))
* publishing only viewable for admins or leads ([#2159](https://github.com/ssc-sp/datahub-portal/issues/2159)) ([ee939c8](https://github.com/ssc-sp/datahub-portal/commit/ee939c88a44af020b45e7e8f7beddf38e5469428))
* Redirect a deleted workspace's section URLs to its dashboard (AB[#4573](https://github.com/ssc-sp/datahub-portal/issues/4573)) ([#2175](https://github.com/ssc-sp/datahub-portal/issues/2175)) ([ec879fb](https://github.com/ssc-sp/datahub-portal/commit/ec879fb0524f98b9516e4ed5296f1ccbbae1d788))
* Restricting Data Steward checkbox to workspace lead or admin ([#2162](https://github.com/ssc-sp/datahub-portal/issues/2162)) ([6952b13](https://github.com/ssc-sp/datahub-portal/commit/6952b1320d4a2f0f532900871e66479d12588e83))
* Restricting the external user expiry date to the future ([#2177](https://github.com/ssc-sp/datahub-portal/issues/2177)) ([35169a9](https://github.com/ssc-sp/datahub-portal/commit/35169a91f96796557cfafba1f36c7911cf954eb9))
* Stop Resource Provisioner workspace PRs from reverting files on the infrastructure main branch ([#2182](https://github.com/ssc-sp/datahub-portal/issues/2182)) ([e7ee164](https://github.com/ssc-sp/datahub-portal/commit/e7ee1640cdb2d9301a18c0f7e51e5ebe6d344a6d))
* Storage access and deletion state for Protected B workspaces (AB[#4566](https://github.com/ssc-sp/datahub-portal/issues/4566), AB[#4567](https://github.com/ssc-sp/datahub-portal/issues/4567), AB[#4572](https://github.com/ssc-sp/datahub-portal/issues/4572)) ([#2174](https://github.com/ssc-sp/datahub-portal/issues/2174)) ([311c44f](https://github.com/ssc-sp/datahub-portal/commit/311c44f21a6c01a321fb023d0da642684cb96b06))
* Track and assign Protected B subnet groups, with status and range on the Networking page ([#2183](https://github.com/ssc-sp/datahub-portal/issues/2183)) ([24c8d45](https://github.com/ssc-sp/datahub-portal/commit/24c8d454bede55c48deaad23285ee5a49e123a5e))
* user should not see removed workspaces in workspace dropdown list ([#2158](https://github.com/ssc-sp/datahub-portal/issues/2158)) ([5cf5262](https://github.com/ssc-sp/datahub-portal/commit/5cf52625b83677ccda9fb59f0a7dbb27917d856d))

## [10.3.0](https://github.com/ssc-sp/datahub-portal/compare/v10.2.0...v10.3.0) (2026-10-27)


### Features

* Accessibility improvements for the PostgreSQL page ([#2142](https://github.com/ssc-sp/datahub-portal/issues/2142)) ([6925b69](https://github.com/ssc-sp/datahub-portal/commit/6925b69f3fea00526d58d39451bd72682b283bb1))
* Accessible form for the support request form ([#2127](https://github.com/ssc-sp/datahub-portal/issues/2127)) ([1057c09](https://github.com/ssc-sp/datahub-portal/commit/1057c09d103911f0d399723efa1c47590550a1d8))
* added repo reset before changes in resource provisioner ([#2087](https://github.com/ssc-sp/datahub-portal/issues/2087)) ([32e0dd5](https://github.com/ssc-sp/datahub-portal/commit/32e0dd547b116ac7f4041352f574ba3493509cad))
* Docker build for python user provisioner function ([#2128](https://github.com/ssc-sp/datahub-portal/issues/2128)) ([6283d4d](https://github.com/ssc-sp/datahub-portal/commit/6283d4d323e9f10f1f0835c6ed2d6a8854987e7f))
* Improvements to layout for SettingsField components ([#2157](https://github.com/ssc-sp/datahub-portal/issues/2157)) ([fa87363](https://github.com/ssc-sp/datahub-portal/commit/fa873631922a434a82a92d6557cff04837c678a6))
* Making the add user forms in workspaces accessible ([#2121](https://github.com/ssc-sp/datahub-portal/issues/2121)) ([ad453fc](https://github.com/ssc-sp/datahub-portal/commit/ad453fc6920c263abc260f7db41ea1361fe4031f))
* Making the create a workspace form accessible ([#2130](https://github.com/ssc-sp/datahub-portal/issues/2130)) ([ab4f9a0](https://github.com/ssc-sp/datahub-portal/commit/ab4f9a04b0bee7da2a404b55d0f1279f902cf0d3))
* Making the web app configuration form and page accessible ([#2133](https://github.com/ssc-sp/datahub-portal/issues/2133)) ([b9d2e4b](https://github.com/ssc-sp/datahub-portal/commit/b9d2e4b85f031736962a67324a169e2a1003b695))
* New AccountSettingsPage and reformatted PersonalSidebar ([#2135](https://github.com/ssc-sp/datahub-portal/issues/2135)) ([9da8bbf](https://github.com/ssc-sp/datahub-portal/commit/9da8bbfbbc02554544a0cd42bac60050a11676e1))
* new unclass/PB logic to select TF enhanced modules ([#2154](https://github.com/ssc-sp/datahub-portal/issues/2154)) ([672821a](https://github.com/ssc-sp/datahub-portal/commit/672821a8d743ab1aa0e31d5b6316c1af72433149))
* Swapping the announcement carousel to use notice components ([#2134](https://github.com/ssc-sp/datahub-portal/issues/2134)) ([a83ed51](https://github.com/ssc-sp/datahub-portal/commit/a83ed51bb44f53a96285c27d671b81c4950b4216))
* Unity catalog synchronization in python function ([#2138](https://github.com/ssc-sp/datahub-portal/issues/2138)) ([291b141](https://github.com/ssc-sp/datahub-portal/commit/291b1418cb98ec708a7f4a3b050d50aadd114431))
* Updating bring-your-own-storage for a11y and to align with default storage ([#2131](https://github.com/ssc-sp/datahub-portal/issues/2131)) ([1e1ed34](https://github.com/ssc-sp/datahub-portal/commit/1e1ed345b3d4e8243e4377f2e6543f3e274342e5))
* Updating invited FSDH Entra user's display names to match their Entra account ([#2125](https://github.com/ssc-sp/datahub-portal/issues/2125)) ([9659452](https://github.com/ssc-sp/datahub-portal/commit/96594526b25331e72c4279cbfc550cd9f5d7dc15))
* Updating the metadata page to add missing GCHostingWorkspaceDetails data and display FSDH metadata ([#2145](https://github.com/ssc-sp/datahub-portal/issues/2145)) ([e97ec4b](https://github.com/ssc-sp/datahub-portal/commit/e97ec4b6dac106d3967362615583f70ecbc52b17))


### Bug Fixes

* accessibility colour fix on homepage workspace tags ([#2147](https://github.com/ssc-sp/datahub-portal/issues/2147)) ([de8a499](https://github.com/ssc-sp/datahub-portal/commit/de8a499a2d01814e8c286748b416ed1693c232c9))
* add missing sql auth package ([#2150](https://github.com/ssc-sp/datahub-portal/issues/2150)) ([4553217](https://github.com/ssc-sp/datahub-portal/commit/4553217f184f04d363301b7e6ef36c5e42dfb78b))
* **deps:** update azure sdks ([#2090](https://github.com/ssc-sp/datahub-portal/issues/2090)) ([05128e2](https://github.com/ssc-sp/datahub-portal/commit/05128e290f3df16bba202c611d11c03475afe35b))
* Disabling health check "Run" button while health check is running ([#2153](https://github.com/ssc-sp/datahub-portal/issues/2153)) ([5e27973](https://github.com/ssc-sp/datahub-portal/commit/5e279733942870c3f2a78e5b3c8bacabea3cf0a9))
* Display correctly localized invite link to external user ([#2155](https://github.com/ssc-sp/datahub-portal/issues/2155)) ([93bc405](https://github.com/ssc-sp/datahub-portal/commit/93bc4055417d6f0f3f113d196ea7305c874ef091))
* Filtering disabled users out from workspace users page and count ([#2114](https://github.com/ssc-sp/datahub-portal/issues/2114)) ([4d76aa2](https://github.com/ssc-sp/datahub-portal/commit/4d76aa2f8701afcb6561b6ba7873a793f64eabd5))
* fixed error messages in RP with PRs ([#2141](https://github.com/ssc-sp/datahub-portal/issues/2141)) ([1985c6c](https://github.com/ssc-sp/datahub-portal/commit/1985c6cacc9632e6f2408f8433bbfd5585814307))
* fixed logic for external user changes ([#2113](https://github.com/ssc-sp/datahub-portal/issues/2113)) ([22d88c4](https://github.com/ssc-sp/datahub-portal/commit/22d88c49d3b58631140841386b4590744056645c))
* Fixing an issue where nested files wrongly cannot be downloaded ([#2126](https://github.com/ssc-sp/datahub-portal/issues/2126)) ([b666758](https://github.com/ssc-sp/datahub-portal/commit/b6667585809199529199b569e83091176b719b37))
* function doesn't start because of sql auth package and scoping ([#2151](https://github.com/ssc-sp/datahub-portal/issues/2151)) ([0dd1a63](https://github.com/ssc-sp/datahub-portal/commit/0dd1a634566b3df7fce995c9e4042281e962ed19))
* health check queue is consumed by portal ([#2119](https://github.com/ssc-sp/datahub-portal/issues/2119)) ([27050e9](https://github.com/ssc-sp/datahub-portal/commit/27050e9b0ca80f93b94dda00313ead34e2f4b665))
* pkg update to address security vulnerabilities and test mtp update ([#2148](https://github.com/ssc-sp/datahub-portal/issues/2148)) ([3db01b9](https://github.com/ssc-sp/datahub-portal/commit/3db01b90822ec90499566c07ba39ef973c18c730))
* python image build error ([#2129](https://github.com/ssc-sp/datahub-portal/issues/2129)) ([469859b](https://github.com/ssc-sp/datahub-portal/commit/469859be137c2b31c958265954b9370552c33e48))
* resource provisioner merging strategy was causing invalid json files ([#2132](https://github.com/ssc-sp/datahub-portal/issues/2132)) ([300a929](https://github.com/ssc-sp/datahub-portal/commit/300a929e6ee56cf290e059ad15c136caa615cf22))
* updated settings management to work with new 163ent environment ([#2117](https://github.com/ssc-sp/datahub-portal/issues/2117)) ([260afbc](https://github.com/ssc-sp/datahub-portal/commit/260afbce5ea92fe1a00cce01061cee4ad8264665))

## [10.2.0](https://github.com/ssc-sp/datahub-portal/compare/v10.1.0...v10.2.0) (2026-08-28)


### Features

* Storage metadata editing in Storage Explorer ([#2102](https://github.com/ssc-sp/datahub-portal/issues/2102)) ([3d1ba8d](https://github.com/ssc-sp/datahub-portal/commit/3d1ba8d6a6c10483881da925e296ab6af528cb02))
* Storage tiers in the storage explorer ([#2098](https://github.com/ssc-sp/datahub-portal/issues/2098)) ([e890b25](https://github.com/ssc-sp/datahub-portal/commit/e890b256467c2cded6af3f4398d4fb6e26e8e19f))


### Bug Fixes

* Admin settings icon colour fix ([#2109](https://github.com/ssc-sp/datahub-portal/issues/2109)) ([39c0266](https://github.com/ssc-sp/datahub-portal/commit/39c02662bef1920905c1ce0cfc08a6eaf2e1625c))
* Fix for synchronization for `new-project-template` and sync container permissions ([#2111](https://github.com/ssc-sp/datahub-portal/issues/2111)) ([41ec889](https://github.com/ssc-sp/datahub-portal/commit/41ec889f7453997e054817296ced70b7c43be661))
* Removing an extra fieldset tag causing a11y issues ([#2107](https://github.com/ssc-sp/datahub-portal/issues/2107)) ([dbc28c1](https://github.com/ssc-sp/datahub-portal/commit/dbc28c1aa6c3b22dae8c06a0b22482ad40d14fa8))

## [10.1.0](https://github.com/ssc-sp/datahub-portal/compare/v10.0.0...v10.1.0) (2026-08-21)


### Features

* remove workspace feature branches on merge  ([#2073](https://github.com/ssc-sp/datahub-portal/issues/2073)) ([53328ce](https://github.com/ssc-sp/datahub-portal/commit/53328ceea810bbc46331d6846fcd91818fdc2355))
* Separating IsInvitationTokenValidAsync and new InviteExpired page ([#2099](https://github.com/ssc-sp/datahub-portal/issues/2099)) ([5645e6c](https://github.com/ssc-sp/datahub-portal/commit/5645e6cc2acea463bde03f3e307845abad985996))


### Bug Fixes

* added service bus id ([#2101](https://github.com/ssc-sp/datahub-portal/issues/2101)) ([035e2d1](https://github.com/ssc-sp/datahub-portal/commit/035e2d1816caa339502c31b195d69ba7a3e19677))
* **deps:** update .net core & extensions to 10.0.10 ([#2078](https://github.com/ssc-sp/datahub-portal/issues/2078)) ([6a0b33c](https://github.com/ssc-sp/datahub-portal/commit/6a0b33cba937f4bae77d6a80a59eb4add1ffa72c))
* **deps:** update dependency mudblazor to 9.7.0 ([#2079](https://github.com/ssc-sp/datahub-portal/issues/2079)) ([63a5d86](https://github.com/ssc-sp/datahub-portal/commit/63a5d86291f4a89af73ab37152c05ee68b6ca3cd))
* **deps:** update microsoft identity ([#2080](https://github.com/ssc-sp/datahub-portal/issues/2080)) ([3dc6ba6](https://github.com/ssc-sp/datahub-portal/commit/3dc6ba6f76ed91526056dd3f6b514569a7ce7996))
* fixed metadata db initialization and historical migrations ([#2100](https://github.com/ssc-sp/datahub-portal/issues/2100)) ([706c0f3](https://github.com/ssc-sp/datahub-portal/commit/706c0f371a3f050e21fb516ac655102e4f80239e))
* Logging and other fixes on dotnet function ([#2088](https://github.com/ssc-sp/datahub-portal/issues/2088)) ([c2e7cef](https://github.com/ssc-sp/datahub-portal/commit/c2e7cef618cf4e415b9977e72f31a1144ea1badd))
* misc small fixes for external users ([#2086](https://github.com/ssc-sp/datahub-portal/issues/2086)) ([8bfdf9b](https://github.com/ssc-sp/datahub-portal/commit/8bfdf9b085153c5b1c1e7960fb76480d42f20716))
* more function fixes ([#2089](https://github.com/ssc-sp/datahub-portal/issues/2089)) ([af4d1fd](https://github.com/ssc-sp/datahub-portal/commit/af4d1fd5f99eb43ab286b9297361f2722cf1df4d))
* **tests:** preserve main branch ([#2082](https://github.com/ssc-sp/datahub-portal/issues/2082)) ([83113ca](https://github.com/ssc-sp/datahub-portal/commit/83113ca32e022cb5947ab44bcc4ec8b3eedf4ed2))

## [10.0.0](https://github.com/ssc-sp/datahub-portal/compare/v9.0.1...v10.0.0) (2026-07-29)


### ⚠ BREAKING CHANGES

* reorg storage containers and UI for external users ([#2036](https://github.com/ssc-sp/datahub-portal/issues/2036))

### Features

* Adding note and link between User and External User pages ([#2061](https://github.com/ssc-sp/datahub-portal/issues/2061)) ([9362cd3](https://github.com/ssc-sp/datahub-portal/commit/9362cd38db8fa414f06d0710743744fd4864ea82))
* Changes to the help page to clearly communicate ticket status to users ([#2066](https://github.com/ssc-sp/datahub-portal/issues/2066)) ([5ffd364](https://github.com/ssc-sp/datahub-portal/commit/5ffd364b9055715483a1100a8004ca476faabf00))
* completed flows for AV scans ([#2062](https://github.com/ssc-sp/datahub-portal/issues/2062)) ([48f2f2d](https://github.com/ssc-sp/datahub-portal/commit/48f2f2dbcdc9637567cd1241a73c2847a7e2d656))
* reorg storage containers and UI for external users ([#2036](https://github.com/ssc-sp/datahub-portal/issues/2036)) ([c517bdd](https://github.com/ssc-sp/datahub-portal/commit/c517bdd6a06b33dab51eaa1c6ed6040f58c9759c))
* Updating the external users page to let a lead copy/paste the activation code ([#2067](https://github.com/ssc-sp/datahub-portal/issues/2067)) ([6373af2](https://github.com/ssc-sp/datahub-portal/commit/6373af2ff014e054f905fb1db2019bddb56bf19e))


### Bug Fixes

* **deps:** update azure sdks ([#2040](https://github.com/ssc-sp/datahub-portal/issues/2040)) ([a837e18](https://github.com/ssc-sp/datahub-portal/commit/a837e18b36a882a914902c6fb44c4ef2c4445969))
* **deps:** update microsoft identity ([#2041](https://github.com/ssc-sp/datahub-portal/issues/2041)) ([81b8c53](https://github.com/ssc-sp/datahub-portal/commit/81b8c530febf3a21da98cebb587bb101a1d84326))
* Displaying activation link and pending status for external users in multiple workspaces ([#2065](https://github.com/ssc-sp/datahub-portal/issues/2065)) ([feed00a](https://github.com/ssc-sp/datahub-portal/commit/feed00ab5b0ee197e7c1ac00716af63e61878e72))
* fixed refresh on file upload for external users ([#2068](https://github.com/ssc-sp/datahub-portal/issues/2068)) ([592e3d0](https://github.com/ssc-sp/datahub-portal/commit/592e3d01811e73f06f0006c251177da5a7a3d337))
* Fixing the not found page currently using the old public layout ([#2060](https://github.com/ssc-sp/datahub-portal/issues/2060)) ([96a4db6](https://github.com/ssc-sp/datahub-portal/commit/96a4db6183b9d0dd0bd5bde929470ca14ca966f2))
* Letting workspace leads re-send invites after expiry ([#2070](https://github.com/ssc-sp/datahub-portal/issues/2070)) ([cee2755](https://github.com/ssc-sp/datahub-portal/commit/cee27551f65337608266c8b369e1f7b05ad4ffd6))

## [9.0.1](https://github.com/ssc-sp/datahub-portal/compare/v9.0.0...v9.0.1) (2026-07-14)


### Bug Fixes

* convert rersource provision to auto merge methodology vs Create, approve and Close. ([#2056](https://github.com/ssc-sp/datahub-portal/issues/2056)) ([bf0943b](https://github.com/ssc-sp/datahub-portal/commit/bf0943bbd4218cb9c4f121230568f32e4ad7a48f))
* **deps:** update dependency system.net.http.json to 10.0.9 ([#2034](https://github.com/ssc-sp/datahub-portal/issues/2034)) ([a258430](https://github.com/ssc-sp/datahub-portal/commit/a258430af5a73cc6048290b9160413e9ff0afed7))
* Fixed an issue where non-admins would be prompted to visit the toolbox if a workspace has no tools ([#2055](https://github.com/ssc-sp/datahub-portal/issues/2055)) ([4303fb7](https://github.com/ssc-sp/datahub-portal/commit/4303fb7a2f00b298158a9e8652d5ec2881a8e6a2))
* Fixing an issue where an external user's role isn't updated from the dialog ([#2054](https://github.com/ssc-sp/datahub-portal/issues/2054)) ([a76f419](https://github.com/ssc-sp/datahub-portal/commit/a76f4196b426d68130baeabd1fe53b3ce9f319f9))
* Reverting Localizer to 1.0.3 and adding relevant unit tests ([#2058](https://github.com/ssc-sp/datahub-portal/issues/2058)) ([fc3847c](https://github.com/ssc-sp/datahub-portal/commit/fc3847cb792f8e73f3d17236838885ca766385ca))

## [9.0.0](https://github.com/ssc-sp/datahub-portal/compare/v8.7.1...v9.0.0) (2026-07-09)


### ⚠ BREAKING CHANGES

* dotnet 10 upgrade, central package management, azure package upgrades, security vulnerabilities fixed and vnet management in portal ([#1934](https://github.com/ssc-sp/datahub-portal/issues/1934))

### Features

* Adding AuthLevel to DatahubAuthView to display content to all users (GC or external) in a workspace ([#1924](https://github.com/ssc-sp/datahub-portal/issues/1924)) ([ee12707](https://github.com/ssc-sp/datahub-portal/commit/ee12707cb2f211469ea759cad91f36d236e53dba))
* Allowing external users to access their account settings, announcement page, and the support page ([#1991](https://github.com/ssc-sp/datahub-portal/issues/1991)) ([a2fa3f1](https://github.com/ssc-sp/datahub-portal/commit/a2fa3f101af7908797aeec77467fc5495e9ff94a))
* assign pb subnets ([#1936](https://github.com/ssc-sp/datahub-portal/issues/1936)) ([ea158b7](https://github.com/ssc-sp/datahub-portal/commit/ea158b74d79897e8a96a29cc5592b352d7c85de1))
* authentication improvements ([#2004](https://github.com/ssc-sp/datahub-portal/issues/2004)) ([272ef7e](https://github.com/ssc-sp/datahub-portal/commit/272ef7ec3d5c57cfe8a943f8d4ded7f2a64ffc27))
* Change token expiration to 24 hours and unit tests ([#1911](https://github.com/ssc-sp/datahub-portal/issues/1911)) ([13a7e3e](https://github.com/ssc-sp/datahub-portal/commit/13a7e3ed0506fcf3c110adcbb2f78af5a96e1d7c))
* clam av scan results ([#1965](https://github.com/ssc-sp/datahub-portal/issues/1965)) ([865e651](https://github.com/ssc-sp/datahub-portal/commit/865e651271c9dff5f079efbe74212f62ea017d5f))
* dotnet 10 upgrade, central package management, azure package upgrades, security vulnerabilities fixed and vnet management in portal ([#1934](https://github.com/ssc-sp/datahub-portal/issues/1934)) ([38cc764](https://github.com/ssc-sp/datahub-portal/commit/38cc764703e7978e8c962ba048407a78df27102b))
* external logout confirmation page ([#1970](https://github.com/ssc-sp/datahub-portal/issues/1970)) ([29dc9b0](https://github.com/ssc-sp/datahub-portal/commit/29dc9b06d3d27730dbdbbfa04b135739101ddd54))
* external user file upload  ([#1932](https://github.com/ssc-sp/datahub-portal/issues/1932)) ([aa5f5c4](https://github.com/ssc-sp/datahub-portal/commit/aa5f5c4c3d7804468b9dcfb0187c469f59117b44))
* External user storage explorer features ([#2028](https://github.com/ssc-sp/datahub-portal/issues/2028)) ([12ced8d](https://github.com/ssc-sp/datahub-portal/commit/12ced8d949eee900e4fa9df367553349ae46aeda))
* External user terms and conditions page ([#1931](https://github.com/ssc-sp/datahub-portal/issues/1931)) ([1c25601](https://github.com/ssc-sp/datahub-portal/commit/1c25601e97932ab392dcb271085832c92db5f051))
* mudblazor v9.4 ([#1954](https://github.com/ssc-sp/datahub-portal/issues/1954)) ([ec7d345](https://github.com/ssc-sp/datahub-portal/commit/ec7d345abd72dac5ab5083d1e421686ab9c68cb2))
* Replace storage key access with user impersonation for azure storage ([#1952](https://github.com/ssc-sp/datahub-portal/issues/1952)) ([6050638](https://github.com/ssc-sp/datahub-portal/commit/6050638fc0db7336185a97e2bb7b8745da6ba19a))
* UI improvements for external users in a workspace ([#1930](https://github.com/ssc-sp/datahub-portal/issues/1930)) ([7166759](https://github.com/ssc-sp/datahub-portal/commit/716675943f87be28936ab426e94a30e88595fa67))
* updated managed identity configuration to allow userId ([#1966](https://github.com/ssc-sp/datahub-portal/issues/1966)) ([905d831](https://github.com/ssc-sp/datahub-portal/commit/905d831bff80faacee4b5151ce67100041e677a0))


### Bug Fixes

* a11y fix for colours on sidebar in dark theme ([#1996](https://github.com/ssc-sp/datahub-portal/issues/1996)) ([a1c35da](https://github.com/ssc-sp/datahub-portal/commit/a1c35daec0cb05640c04846dd8c1f4f449168408))
* added signout configuration ([#1983](https://github.com/ssc-sp/datahub-portal/issues/1983)) ([2f54259](https://github.com/ssc-sp/datahub-portal/commit/2f5425906d3721a2105ece127bac4eb7d6597892))
* added signouturl to show page after GCCF signout ([#1923](https://github.com/ssc-sp/datahub-portal/issues/1923)) ([dd61a4f](https://github.com/ssc-sp/datahub-portal/commit/dd61a4f29f222c42983f870e17414efedf3f0b78))
* Adding a missing service to Infrastructure ConfigureServices.cs ([#1951](https://github.com/ssc-sp/datahub-portal/issues/1951)) ([fd9a95b](https://github.com/ssc-sp/datahub-portal/commit/fd9a95be0550493a29e1b86217ce9bb5d39c3d54))
* adding PrimaryContrastText to PaletteDark ([#2023](https://github.com/ssc-sp/datahub-portal/issues/2023)) ([0e68ff1](https://github.com/ssc-sp/datahub-portal/commit/0e68ff1fac1d8a8ae4a21bc0e6a32e45b4405373))
* cache busting ([#1975](https://github.com/ssc-sp/datahub-portal/issues/1975)) ([91ae707](https://github.com/ssc-sp/datahub-portal/commit/91ae70761376199deaaad1bb818a5a065131f71d))
* Catching an exception when a component is disposed before JSinterop can occur ([#1982](https://github.com/ssc-sp/datahub-portal/issues/1982)) ([e1fa840](https://github.com/ssc-sp/datahub-portal/commit/e1fa8402580482c8669003ab71d074dc10e608fc))
* converted graph calls to managed identity ([#1986](https://github.com/ssc-sp/datahub-portal/issues/1986)) ([d34d476](https://github.com/ssc-sp/datahub-portal/commit/d34d4760c006bd0fdd005e8e0d49c936223332cf))
* **deps:** lock file maintenance ([#1985](https://github.com/ssc-sp/datahub-portal/issues/1985)) ([0ad64cb](https://github.com/ssc-sp/datahub-portal/commit/0ad64cb11df9844d4e8b31057e65931043bbb03b))
* **deps:** update azure sdks ([#1998](https://github.com/ssc-sp/datahub-portal/issues/1998)) ([4fc4e98](https://github.com/ssc-sp/datahub-portal/commit/4fc4e9869fd5d94317255852f1ac30c5030ebf43))
* **deps:** update dependency bytexdigital.blazor.components.cookieconsent to 1.3.0 ([#1950](https://github.com/ssc-sp/datahub-portal/issues/1950)) ([2605153](https://github.com/ssc-sp/datahub-portal/commit/2605153c96c73b4d8aa9da420887574c2536382a))
* **deps:** update masstransit ecosystem to 8.5.10 ([#2003](https://github.com/ssc-sp/datahub-portal/issues/2003)) ([bfd37a4](https://github.com/ssc-sp/datahub-portal/commit/bfd37a47335ce2906eb15d027805b0f360ed3323))
* **deps:** update microsoft identity ([#2006](https://github.com/ssc-sp/datahub-portal/issues/2006)) ([5eba46f](https://github.com/ssc-sp/datahub-portal/commit/5eba46fb4272753ce8ef8ede0e9f6ff5776f6a9b))
* **deps:** update miscellaneous dependencies to 4.0.24.1 ([#2009](https://github.com/ssc-sp/datahub-portal/issues/2009)) ([00310e4](https://github.com/ssc-sp/datahub-portal/commit/00310e4e812ebdbebde95c486e17f64d9c8eb997))
* **deps:** update mudblazor ecosystem to 9.5.0 ([#2007](https://github.com/ssc-sp/datahub-portal/issues/2007)) ([6a4f9ec](https://github.com/ssc-sp/datahub-portal/commit/6a4f9ec40f31d3fc904a35eda4a9690e0f7fbf5c))
* external user storage fixes ([#1918](https://github.com/ssc-sp/datahub-portal/issues/1918)) ([32e2b0d](https://github.com/ssc-sp/datahub-portal/commit/32e2b0d2449dc1a75d98f0d40e947ac0df897c82))
* Fixed a bug where projects still appear in UserProjects even if you've been removed ([#2038](https://github.com/ssc-sp/datahub-portal/issues/2038)) ([9456949](https://github.com/ssc-sp/datahub-portal/commit/94569497333cf0c4a421a8ed4c68a37c926cea30))
* Fixed an issue where you couldn't update an external user's details ([#2048](https://github.com/ssc-sp/datahub-portal/issues/2048)) ([b436732](https://github.com/ssc-sp/datahub-portal/commit/b43673280ec8a328531e301eec13e92ffdff2415))
* fixed KeyVaultCoreService api calls to kv service ([#1984](https://github.com/ssc-sp/datahub-portal/issues/1984)) ([6dd32d2](https://github.com/ssc-sp/datahub-portal/commit/6dd32d2c63cfcfc27b74758486e094b65e9ac8b3))
* Fixed the account page failing to show workspaces that you're "Lead" in ([#1964](https://github.com/ssc-sp/datahub-portal/issues/1964)) ([8d5d00d](https://github.com/ssc-sp/datahub-portal/commit/8d5d00df542e7c9dcd4160b38317023fcca92b06))
* Fixing issue displaying department names in new prod workspaces ([#1937](https://github.com/ssc-sp/datahub-portal/issues/1937)) ([0ba64c4](https://github.com/ssc-sp/datahub-portal/commit/0ba64c4a7f2595c48ab93aa658c5b84bc8ab7fde))
* Fixing the issue where UUID-type DatahubAuthView components wouldn't display their content ([#1953](https://github.com/ssc-sp/datahub-portal/issues/1953)) ([dc700cc](https://github.com/ssc-sp/datahub-portal/commit/dc700ccf1362b076d01b9d3faae5c3a84f1ea0ef))
* Hid the settings page for external users ([#2050](https://github.com/ssc-sp/datahub-portal/issues/2050)) ([729a1ec](https://github.com/ssc-sp/datahub-portal/commit/729a1ec43e6680a627207c970381903b90dd2c7c))
* Keeping external users out of workspace members list ([#1933](https://github.com/ssc-sp/datahub-portal/issues/1933)) ([55f2af2](https://github.com/ssc-sp/datahub-portal/commit/55f2af265d092016fe4f5a88a0233e6facfee692))
* missing migration for external user access and 404 fixes ([#2024](https://github.com/ssc-sp/datahub-portal/issues/2024)) ([033ea50](https://github.com/ssc-sp/datahub-portal/commit/033ea503862376e2830ad6f007bf9cf0db3329bb))
* NU1605 restore downgrade ([#1928](https://github.com/ssc-sp/datahub-portal/issues/1928)) ([5497d69](https://github.com/ssc-sp/datahub-portal/commit/5497d6956176002f65d9af60ae426969f618e85d))
* pipeline issues due to dependencies ([#1920](https://github.com/ssc-sp/datahub-portal/issues/1920)) ([e3439c8](https://github.com/ssc-sp/datahub-portal/commit/e3439c85f2b79e590bd6c44668620ef97c366b1f))
* refactored MSGraphService to use centralized credential service ([#1987](https://github.com/ssc-sp/datahub-portal/issues/1987)) ([e80aea7](https://github.com/ssc-sp/datahub-portal/commit/e80aea7acdba67be3ed6fe34aa27fc2211963b24))
* Repos page crash in workspaces ([#1988](https://github.com/ssc-sp/datahub-portal/issues/1988)) ([3b18843](https://github.com/ssc-sp/datahub-portal/commit/3b1884387a8175c1b804c341a1be8a1b7b283e0e))
* resolve build and vulnerability issue with sqlite ([#2008](https://github.com/ssc-sp/datahub-portal/issues/2008)) ([3a9c4e6](https://github.com/ssc-sp/datahub-portal/commit/3a9c4e6a2375a125f247a3560ce87f684ad9ff18))
* Setting the resources link on the support page to the docs site ([#1929](https://github.com/ssc-sp/datahub-portal/issues/1929)) ([238402d](https://github.com/ssc-sp/datahub-portal/commit/238402d5ca59508b0bbd0d664a54edf9655e6540))
* storage button styling and rework ([#2037](https://github.com/ssc-sp/datahub-portal/issues/2037)) ([ca3f033](https://github.com/ssc-sp/datahub-portal/commit/ca3f0331003e1b3bc68f97f2452286d47d342bfd))
* suffix is lost after reconfiguring workspace ([#1935](https://github.com/ssc-sp/datahub-portal/issues/1935)) ([a924629](https://github.com/ssc-sp/datahub-portal/commit/a92462919e52bed1b8f7c3ea652eb5ad3012027c))
* Updating external users management page to lead only and putting it behind feature flag ([#1922](https://github.com/ssc-sp/datahub-portal/issues/1922)) ([c1bd4c1](https://github.com/ssc-sp/datahub-portal/commit/c1bd4c15cbdc00a75b9a4ca0886c5b48270716a7))
* web app access for external user ([#1927](https://github.com/ssc-sp/datahub-portal/issues/1927)) ([3244dd9](https://github.com/ssc-sp/datahub-portal/commit/3244dd945f6f26ba449d22b3481f55afad1eab13))
* workaround for local testing and cert validation with ssl capture ([#1963](https://github.com/ssc-sp/datahub-portal/issues/1963)) ([1f8fc39](https://github.com/ssc-sp/datahub-portal/commit/1f8fc3955addf35d1758f83e43ce2948da610331))

## [8.7.1](https://github.com/ssc-sp/datahub-portal/compare/v8.7.0...v8.7.1) (2026-04-07)


### Bug Fixes

* updated external-uploads logic ([#1913](https://github.com/ssc-sp/datahub-portal/issues/1913)) ([d29c3e0](https://github.com/ssc-sp/datahub-portal/commit/d29c3e0f51addb4474516bb59a72124f4c507f32))

## [8.7.0](https://github.com/ssc-sp/datahub-portal/compare/v8.6.0...v8.7.0) (2026-04-02)


### Features

* Added unit tests for external invitation service ([#1902](https://github.com/ssc-sp/datahub-portal/issues/1902)) ([ea6771d](https://github.com/ssc-sp/datahub-portal/commit/ea6771d1a680a449722a77377232e87f5d2a213f))
* bilingual URL in external user invitation email ([#1906](https://github.com/ssc-sp/datahub-portal/issues/1906)) ([62ebb5f](https://github.com/ssc-sp/datahub-portal/commit/62ebb5f07c177df1d7888950200d84647ed322d3))
* storage explorer changes for external users ([#1848](https://github.com/ssc-sp/datahub-portal/issues/1848)) ([a1671e4](https://github.com/ssc-sp/datahub-portal/commit/a1671e43a8041b5967092563484c5e3da2b767db))
* Workspace invitation services and complete workflow ([#1900](https://github.com/ssc-sp/datahub-portal/issues/1900)) ([3e7aa0b](https://github.com/ssc-sp/datahub-portal/commit/3e7aa0b96d6bb84debd78a63e19661fecf593387))


### Bug Fixes

* added missing url escape ([#1905](https://github.com/ssc-sp/datahub-portal/issues/1905)) ([292a2ca](https://github.com/ssc-sp/datahub-portal/commit/292a2caffcf1933fe4474b1d763ac829617bd536))
* added url fix for culturecontroller redirects ([#1907](https://github.com/ssc-sp/datahub-portal/issues/1907)) ([16cff48](https://github.com/ssc-sp/datahub-portal/commit/16cff4868d036f2ff3fdc3c178a1811a13c00a64))
* Attempting to fix a crash when admin access is enabled in a workspace ([#1915](https://github.com/ssc-sp/datahub-portal/issues/1915)) ([53c78c0](https://github.com/ssc-sp/datahub-portal/commit/53c78c0e6a95011bb3484e5a70b6b9fc05ce41c4))
* Fixing failure to invite new users ([#1916](https://github.com/ssc-sp/datahub-portal/issues/1916)) ([007a006](https://github.com/ssc-sp/datahub-portal/commit/007a0065d7d560503152bf18a52794f2a1ff6040))
* gccf additional fixes ([#1908](https://github.com/ssc-sp/datahub-portal/issues/1908)) ([47a80c6](https://github.com/ssc-sp/datahub-portal/commit/47a80c67a690a014d525be5f8a98be8c6ae28b4b))
* Swapping disable, invite terms ([#1912](https://github.com/ssc-sp/datahub-portal/issues/1912)) ([3516965](https://github.com/ssc-sp/datahub-portal/commit/3516965b8d7cad87a7e34e29c657377110f9908b))

## [8.6.0](https://github.com/ssc-sp/datahub-portal/compare/v8.5.0...v8.6.0) (2026-03-16)


### Features

* added caching for workspace versions and streamlined path ([#1893](https://github.com/ssc-sp/datahub-portal/issues/1893)) ([58cc8fb](https://github.com/ssc-sp/datahub-portal/commit/58cc8fb48301fb96c3e58411eb657707363f03d7))
* Adding GC Notify email for a new user invite ([#1899](https://github.com/ssc-sp/datahub-portal/issues/1899)) ([0c30bd8](https://github.com/ssc-sp/datahub-portal/commit/0c30bd8ba826e8d66a33d28d05db31e2da15e4e9))
* External users page ([#1890](https://github.com/ssc-sp/datahub-portal/issues/1890)) ([4ce7654](https://github.com/ssc-sp/datahub-portal/commit/4ce765490fc986484309c38bc15f45b03826bf0b))
* Restrict pages for external users ([#1897](https://github.com/ssc-sp/datahub-portal/issues/1897)) ([c674740](https://github.com/ssc-sp/datahub-portal/commit/c674740aeda6994abb99f9040c2644f2dc7780ef))


### Bug Fixes

* Adding the environment topbar on web app share page ([#1896](https://github.com/ssc-sp/datahub-portal/issues/1896)) ([6007514](https://github.com/ssc-sp/datahub-portal/commit/60075148bca0ebc3d8142a77875dd59931bddaf3))
* Filters on user projects are now hidden if not applicable or if feature flag blocks it ([#1894](https://github.com/ssc-sp/datahub-portal/issues/1894)) ([2d59956](https://github.com/ssc-sp/datahub-portal/commit/2d59956d427811a6079ffa8817bce225eaf9cb9a))

## [8.5.0](https://github.com/ssc-sp/datahub-portal/compare/v8.4.1...v8.5.0) (2026-03-10)


### Features

* Simulate GCCF users locally and misc GCCF fixes ([#1872](https://github.com/ssc-sp/datahub-portal/issues/1872)) ([bc58873](https://github.com/ssc-sp/datahub-portal/commit/bc588738589aa91f0d1d5fb5ff94ffb102dba7c1))


### Bug Fixes

* added workspace acronym to commit message ([#1885](https://github.com/ssc-sp/datahub-portal/issues/1885)) ([deefe4d](https://github.com/ssc-sp/datahub-portal/commit/deefe4de8aadb51cf26c6ef4ac80281b50e004ea))
* Changed the Environment Variables table to use DatahubAuthView ([#1886](https://github.com/ssc-sp/datahub-portal/issues/1886)) ([766f54b](https://github.com/ssc-sp/datahub-portal/commit/766f54b270a104ecae571b343e6f31e83e53ca58))
* Empty workspaces can now be deleted ([#1879](https://github.com/ssc-sp/datahub-portal/issues/1879)) ([bb5a678](https://github.com/ssc-sp/datahub-portal/commit/bb5a67816a2467d428b6b94c58096f9eba15a171))
* Fixed CBR owner access to create workspaces ([#1877](https://github.com/ssc-sp/datahub-portal/issues/1877)) ([f153f54](https://github.com/ssc-sp/datahub-portal/commit/f153f542c82ae53dbb3cd4cfd54133a78d0dce82))
* Fixing a crash on open gov publishing page during the language check ([#1892](https://github.com/ssc-sp/datahub-portal/issues/1892)) ([84e2ba6](https://github.com/ssc-sp/datahub-portal/commit/84e2ba64af1779eae0c1c078b7416b4a02d48260))
* setup correct culture in culture controller for GCCF ([#1884](https://github.com/ssc-sp/datahub-portal/issues/1884)) ([108978a](https://github.com/ssc-sp/datahub-portal/commit/108978a30b79ae83ec6ae82244f581419ea1547e))

## [8.4.1](https://github.com/ssc-sp/datahub-portal/compare/v8.4.0...v8.4.1) (2026-02-09)


### Bug Fixes

* Removing an extra bracket that appears on the database page ([#1868](https://github.com/ssc-sp/datahub-portal/issues/1868)) ([e0877e8](https://github.com/ssc-sp/datahub-portal/commit/e0877e8edac4a32691a06f9794b0010952638f69))
* Workspace role filtering ([#1870](https://github.com/ssc-sp/datahub-portal/issues/1870)) ([b4f7266](https://github.com/ssc-sp/datahub-portal/commit/b4f72664f011a7b12c7521860bc6af7d17f0e1e8))

## [8.4.0](https://github.com/ssc-sp/datahub-portal/compare/v8.3.1...v8.4.0) (2026-02-06)


### Features

* logout and more GCCF stuff ([#1862](https://github.com/ssc-sp/datahub-portal/issues/1862)) ([f0d3a83](https://github.com/ssc-sp/datahub-portal/commit/f0d3a83130fdfbcbbdf9c1bed7a73e046ef413bb))


### Bug Fixes

* Fixing missing topics/workspaces in support requests ([#1861](https://github.com/ssc-sp/datahub-portal/issues/1861)) ([fa28826](https://github.com/ssc-sp/datahub-portal/commit/fa28826a29eac43abac04e7058b51285d03ef6d5))
* HostingServicesController now sets the workspace description in both places ([#1859](https://github.com/ssc-sp/datahub-portal/issues/1859)) ([3d4629b](https://github.com/ssc-sp/datahub-portal/commit/3d4629bd7dfbc91d2621c1d4a8c1e89ce40ed6b2))
* Visiting other user profiles from the workspace dashboard is fixed ([#1864](https://github.com/ssc-sp/datahub-portal/issues/1864)) ([9b57305](https://github.com/ssc-sp/datahub-portal/commit/9b5730582c77f8f499e7a643303a2b84d1c08737))

## [8.3.1](https://github.com/ssc-sp/datahub-portal/compare/v8.3.0...v8.3.1) (2026-02-06)


### Bug Fixes

* Updating StorageHeading name so it appears in file explorer ([#1865](https://github.com/ssc-sp/datahub-portal/issues/1865)) ([246fe68](https://github.com/ssc-sp/datahub-portal/commit/246fe68b76e83fd6d0e54275e24afc7f4a3aeb2b))

## [8.3.0](https://github.com/ssc-sp/datahub-portal/compare/v8.2.2...v8.3.0) (2026-02-05)


### Features

* Implemented user services for GCCF and redirecting to Access Denied when no roles are available ([#1849](https://github.com/ssc-sp/datahub-portal/issues/1849)) ([b45f3b6](https://github.com/ssc-sp/datahub-portal/commit/b45f3b677dc10795a18f2061439f317813f2315e))


### Bug Fixes

* corrected idp claim and fixed layout for access denied ([#1858](https://github.com/ssc-sp/datahub-portal/issues/1858)) ([a5764d7](https://github.com/ssc-sp/datahub-portal/commit/a5764d7df4f685be354ccb499caea3f1a33e662d))
* Fixes for the announcements page ([#1855](https://github.com/ssc-sp/datahub-portal/issues/1855)) ([83534aa](https://github.com/ssc-sp/datahub-portal/commit/83534aadd2ca4b20d1ee19cf29807927cf568a14))
* method spec changes on GetRoleSuffixes(Project_Role role) ([#1860](https://github.com/ssc-sp/datahub-portal/issues/1860)) ([e178c97](https://github.com/ssc-sp/datahub-portal/commit/e178c97a14234fc8e19a722c8679b14a4367a648))

## [8.2.2](https://github.com/ssc-sp/datahub-portal/compare/v8.2.1...v8.2.2) (2026-02-03)


### Bug Fixes

* Adds missing comma to french localization file ([#1854](https://github.com/ssc-sp/datahub-portal/issues/1854)) ([043b9e6](https://github.com/ssc-sp/datahub-portal/commit/043b9e6367476692710521e7305264ca17dfb258))
* Corrected subscription id for terraform backend ([#1843](https://github.com/ssc-sp/datahub-portal/issues/1843)) ([b3da91b](https://github.com/ssc-sp/datahub-portal/commit/b3da91ba2d25d89c8b036f8eafa1df50d39b45e4))
* test ([#1845](https://github.com/ssc-sp/datahub-portal/issues/1845)) ([d82b22b](https://github.com/ssc-sp/datahub-portal/commit/d82b22b6db7454923cda6ee1b46eaef11fda202e))

## [8.2.1](https://github.com/ssc-sp/datahub-portal/compare/v8.2.0...v8.2.1) (2026-01-27)


### Bug Fixes

* changing theme colours to meet WCAG standards ([#1837](https://github.com/ssc-sp/datahub-portal/issues/1837)) ([90ebede](https://github.com/ssc-sp/datahub-portal/commit/90ebede9933108b663e93ec3dd88673d395e5a5f))
* db page crashes because of missing sku ([#1840](https://github.com/ssc-sp/datahub-portal/issues/1840)) ([ec21766](https://github.com/ssc-sp/datahub-portal/commit/ec217668570b3a82f88b32c41728abd28041b94d))

## [8.2.0](https://github.com/ssc-sp/datahub-portal/compare/v8.1.0...v8.2.0) (2026-01-27)


### Features

* added environment name to db copy script ([#1824](https://github.com/ssc-sp/datahub-portal/issues/1824)) ([5a07023](https://github.com/ssc-sp/datahub-portal/commit/5a0702330721b64fb19c376968dc972445c6bfe3))
* Admin: publishing blocklist ([#1768](https://github.com/ssc-sp/datahub-portal/issues/1768)) ([d0482b3](https://github.com/ssc-sp/datahub-portal/commit/d0482b347e0e58e4467b63d006dfd01b24a3fc5f))
* disable full controller using FeatureGate ([#1828](https://github.com/ssc-sp/datahub-portal/issues/1828)) ([f755013](https://github.com/ssc-sp/datahub-portal/commit/f755013fae83ed6ea0f18f101cc3794bdc843571))
* improved tracing of GCCF attributes and better exception handling ([#1835](https://github.com/ssc-sp/datahub-portal/issues/1835)) ([fe25293](https://github.com/ssc-sp/datahub-portal/commit/fe252938b8574aeea7431a1e87c23d5fdcb69e3f))
* Remove disabled button for external users ([#1827](https://github.com/ssc-sp/datahub-portal/issues/1827)) ([ddd7cf2](https://github.com/ssc-sp/datahub-portal/commit/ddd7cf2014e8ed13132cd38a7ea2f671f20f946c))


### Bug Fixes

* fixed loaduser clause that prevents Entra users from logging ([#1836](https://github.com/ssc-sp/datahub-portal/issues/1836)) ([3d68430](https://github.com/ssc-sp/datahub-portal/commit/3d68430425ba2c8bfa34dfe2b1792234459de6f4))
* Python function throwing exceptions ([#1838](https://github.com/ssc-sp/datahub-portal/issues/1838)) ([bc0e31b](https://github.com/ssc-sp/datahub-portal/commit/bc0e31becff5ac220d6228cf5030ed50c2c19764))
* removed ResponseType to fall back to default ([#1830](https://github.com/ssc-sp/datahub-portal/issues/1830)) ([0d230d2](https://github.com/ssc-sp/datahub-portal/commit/0d230d2146adf6962f6e8a061fca0ba6f00ceedc))
* replace emojis in psm1 script ([#1839](https://github.com/ssc-sp/datahub-portal/issues/1839)) ([b5e27ae](https://github.com/ssc-sp/datahub-portal/commit/b5e27aeb430132a4e904b9c41b53fd0f7b53c6a4))
* tentative fix for auth forced to basic auth  ([#1833](https://github.com/ssc-sp/datahub-portal/issues/1833)) ([e1ac374](https://github.com/ssc-sp/datahub-portal/commit/e1ac37489ee0c6a5ba73173fca60d77296e2b40b))
* tentative fix for cookie scheme and gccf ([#1834](https://github.com/ssc-sp/datahub-portal/issues/1834)) ([fd5253a](https://github.com/ssc-sp/datahub-portal/commit/fd5253a83bccee617902a278ec2ab38b7e7471b8))
* tentative fix for gccf auth method ([#1832](https://github.com/ssc-sp/datahub-portal/issues/1832)) ([3dfc144](https://github.com/ssc-sp/datahub-portal/commit/3dfc1449dc2854f7982c928bc72120f86afc009a))

## [8.1.0](https://github.com/ssc-sp/datahub-portal/compare/v8.0.0...v8.1.0) (2026-01-16)


### Features

* Added log for gccf in startup ([#1822](https://github.com/ssc-sp/datahub-portal/issues/1822)) ([05318d0](https://github.com/ssc-sp/datahub-portal/commit/05318d06f19a5c5f92d03cc6d5dc185ee8be7024))


### Bug Fixes

* Changing data sensitivity type ([#1816](https://github.com/ssc-sp/datahub-portal/issues/1816)) ([bb23fb1](https://github.com/ssc-sp/datahub-portal/commit/bb23fb1c983ce3a02e7325960940c7a3365a3ad0))
* Migration fix and data model update ([#1825](https://github.com/ssc-sp/datahub-portal/issues/1825)) ([1896ce8](https://github.com/ssc-sp/datahub-portal/commit/1896ce87027c8a781746a4592b54118229ed3fba))
* Removing the extra bracket that appears in storage explorer ([#1820](https://github.com/ssc-sp/datahub-portal/issues/1820)) ([6a6f09c](https://github.com/ssc-sp/datahub-portal/commit/6a6f09c213d539e045ab382bba1f2e7173dea7c3))
* Sensitivity level name change and topbar fix ([#1823](https://github.com/ssc-sp/datahub-portal/issues/1823)) ([e0bde90](https://github.com/ssc-sp/datahub-portal/commit/e0bde90b4d911253fab9b09daaa64d3cf9944143))

## [8.0.0](https://github.com/ssc-sp/datahub-portal/compare/v7.0.3...v8.0.0) (2026-01-13)


### ⚠ BREAKING CHANGES

* Replacing the in-portal documentation with our new user documentation site ([#1805](https://github.com/ssc-sp/datahub-portal/issues/1805))
* New data model to support external users ([#1796](https://github.com/ssc-sp/datahub-portal/issues/1796))

### Features

* Added feature flag library ([#1797](https://github.com/ssc-sp/datahub-portal/issues/1797)) ([a137cf6](https://github.com/ssc-sp/datahub-portal/commit/a137cf64bf19bf7413b1f8c4fbdf8e6434284d29))
* added feature flag to trace claims ([#1819](https://github.com/ssc-sp/datahub-portal/issues/1819)) ([f8e21f9](https://github.com/ssc-sp/datahub-portal/commit/f8e21f947c1fc80fd29baaedb77b339adb6c642c))
* Added new scripts to work with localdb instead of dev database ([#1786](https://github.com/ssc-sp/datahub-portal/issues/1786)) ([6a94433](https://github.com/ssc-sp/datahub-portal/commit/6a94433ccde7a1fe43cb6998337563f66ec2bdb5))
* Adding severity levels to announcements ([#1736](https://github.com/ssc-sp/datahub-portal/issues/1736)) ([2c88615](https://github.com/ssc-sp/datahub-portal/commit/2c88615bab16929f252017259f531a64c2f91ed4))
* Changing environment top bar for security levels ([#1792](https://github.com/ssc-sp/datahub-portal/issues/1792)) ([b5c4c8c](https://github.com/ssc-sp/datahub-portal/commit/b5c4c8ce54a9e339e3d2174fc79b9e030d39c777))
* configure CBRID in TF variables ([#1762](https://github.com/ssc-sp/datahub-portal/issues/1762)) ([2386a62](https://github.com/ssc-sp/datahub-portal/commit/2386a62dc28480a1c580ed9e3f85fd2e4e6b12f4))
* Creation of Access Denied page ([#1795](https://github.com/ssc-sp/datahub-portal/issues/1795)) ([0efd776](https://github.com/ssc-sp/datahub-portal/commit/0efd776969e91c033d52d1b46e9bc41a0bd8f171))
* DB Whitelist IP range dialog  ([#1720](https://github.com/ssc-sp/datahub-portal/issues/1720)) ([8ab2afc](https://github.com/ssc-sp/datahub-portal/commit/8ab2afc027a6e3b0d5f8cad178fc8a4eaab3c4df))
* Detect trusted GC login to restrict Protected B content ([#1769](https://github.com/ssc-sp/datahub-portal/issues/1769)) ([1b58940](https://github.com/ssc-sp/datahub-portal/commit/1b58940711af472f74188cc102a74ed7c7d359fa))
* GCCF skeleton for dev testing ([#1760](https://github.com/ssc-sp/datahub-portal/issues/1760)) ([8bb7018](https://github.com/ssc-sp/datahub-portal/commit/8bb70188a2a1576fb2be3cda00aef98a636a0c59))
* limit file extensions ([#1788](https://github.com/ssc-sp/datahub-portal/issues/1788)) ([9819fc3](https://github.com/ssc-sp/datahub-portal/commit/9819fc3ebd9bfa801c81c6aff3c1276a4e5e519a))
* Login choice page ([#1779](https://github.com/ssc-sp/datahub-portal/issues/1779)) ([e99a7f9](https://github.com/ssc-sp/datahub-portal/commit/e99a7f9a3448942513fb9834c5359b07de615769))
* Mark batch upload ID when adding multiple files ([#1791](https://github.com/ssc-sp/datahub-portal/issues/1791)) ([947af30](https://github.com/ssc-sp/datahub-portal/commit/947af3096a37a1a30cf097b8dd36b32ff8aa9398))
* New data model to support external users ([#1796](https://github.com/ssc-sp/datahub-portal/issues/1796)) ([aea33ac](https://github.com/ssc-sp/datahub-portal/commit/aea33ac38579f157b65c57fa5866ab6975391acd))
* Replacing the in-portal documentation with our new user documentation site ([#1805](https://github.com/ssc-sp/datahub-portal/issues/1805)) ([0d282b6](https://github.com/ssc-sp/datahub-portal/commit/0d282b69d9653d00541940f332b3895343c0f3f5))
* Sending a welcome package when a new workspace is created with the Hosting Services endpoint ([#1765](https://github.com/ssc-sp/datahub-portal/issues/1765)) ([bcaca15](https://github.com/ssc-sp/datahub-portal/commit/bcaca1575a05922271dcd52aaa18a97499a2ef2b))
* simplified GCHostingWorkspaceDetails to Project relation ([#1778](https://github.com/ssc-sp/datahub-portal/issues/1778)) ([04697bd](https://github.com/ssc-sp/datahub-portal/commit/04697bd4b31180b2a5459fafa0099a5a1fbbadf9))
* single script to copy all databases ([#1814](https://github.com/ssc-sp/datahub-portal/issues/1814)) ([9c3915b](https://github.com/ssc-sp/datahub-portal/commit/9c3915b4f622f220a9e88979aa2313b0a6de4b22))
* Terms and Conditions date of last update ([#1761](https://github.com/ssc-sp/datahub-portal/issues/1761)) ([1db7b3a](https://github.com/ssc-sp/datahub-portal/commit/1db7b3afe44d71422a9b1c720969a546074e37f0))
* test successful scan email ([#1794](https://github.com/ssc-sp/datahub-portal/issues/1794)) ([8809af8](https://github.com/ssc-sp/datahub-portal/commit/8809af8626e375b822aa62f32ffdae637d0b8fbb))
* Update function to handle new output params ([#1783](https://github.com/ssc-sp/datahub-portal/issues/1783)) ([9c3507a](https://github.com/ssc-sp/datahub-portal/commit/9c3507a5ba042e0584c4325320892ff84dab6d4d))
* Updates to local db copy script ([#1808](https://github.com/ssc-sp/datahub-portal/issues/1808)) ([70a7184](https://github.com/ssc-sp/datahub-portal/commit/70a7184ba849134339b4eb99cbcf098d8d040c29))
* Version-aware workspace resource definitions ([#1756](https://github.com/ssc-sp/datahub-portal/issues/1756)) ([a22aed1](https://github.com/ssc-sp/datahub-portal/commit/a22aed1e2aa8636b1c87d1218617b6ccff8053b9))
* Workspace security level labels ([#1790](https://github.com/ssc-sp/datahub-portal/issues/1790)) ([d462e41](https://github.com/ssc-sp/datahub-portal/commit/d462e41c3752b4e8cf21f6da5e497b7ae1df7af1))
* Workspace Versioning ([#1757](https://github.com/ssc-sp/datahub-portal/issues/1757)) ([0f065cb](https://github.com/ssc-sp/datahub-portal/commit/0f065cbeb0b3daffe96ddd97b69785803ad57484))


### Bug Fixes

* Adding button label for locked page to i18n ([#1764](https://github.com/ssc-sp/datahub-portal/issues/1764)) ([d68e12a](https://github.com/ssc-sp/datahub-portal/commit/d68e12a05639ff7f3e5aef63326a69fc004e7567))
* build breaking from conflicting nuget packages ([#1751](https://github.com/ssc-sp/datahub-portal/issues/1751)) ([e0f7af4](https://github.com/ssc-sp/datahub-portal/commit/e0f7af4a025250676bd1db0ae7a7c5c9b143ddd9))
* Changed the Locked page to match Login ([#1763](https://github.com/ssc-sp/datahub-portal/issues/1763)) ([a9f21e5](https://github.com/ssc-sp/datahub-portal/commit/a9f21e567aa9abddea4e751df41962e92f578dff))
* enable deletion of old broken workspaces ([#1815](https://github.com/ssc-sp/datahub-portal/issues/1815)) ([7285b61](https://github.com/ssc-sp/datahub-portal/commit/7285b61c89ef40e1547e5d4840ea27e2f1e61926))
* fixed state object ([#1812](https://github.com/ssc-sp/datahub-portal/issues/1812)) ([3852f00](https://github.com/ssc-sp/datahub-portal/commit/3852f001469c4d93e839805ea7740470acaa9566))
* Home page performance improvements ([#1745](https://github.com/ssc-sp/datahub-portal/issues/1745)) ([dfac1f5](https://github.com/ssc-sp/datahub-portal/commit/dfac1f507c89464574d04d8850e84b35eac7f92f))
* Localization and T&C blob storage link ([#1771](https://github.com/ssc-sp/datahub-portal/issues/1771)) ([b19b5ca](https://github.com/ssc-sp/datahub-portal/commit/b19b5ca11b44ce66fa7c5f045332b050279a4dc1))
* Localization for announcement severity editing ([#1748](https://github.com/ssc-sp/datahub-portal/issues/1748)) ([8b72497](https://github.com/ssc-sp/datahub-portal/commit/8b724975b209bb5a4531e11131eebdcf2839733f))
* Localizing the time zones for "Last login" ([#1774](https://github.com/ssc-sp/datahub-portal/issues/1774)) ([92aa852](https://github.com/ssc-sp/datahub-portal/commit/92aa852728b617a70f747c584a892d6f127f42c5))
* Making the workspace acronym case-insensitive ([#1741](https://github.com/ssc-sp/datahub-portal/issues/1741)) ([7c52345](https://github.com/ssc-sp/datahub-portal/commit/7c52345e0644d18bac82a44f22ee6c2d9104bc18))
* minor adjustments to GCCF ([#1810](https://github.com/ssc-sp/datahub-portal/issues/1810)) ([42d6a74](https://github.com/ssc-sp/datahub-portal/commit/42d6a74eb99e82822b042ffed8ef2000968ac115))
* minor nuget updates and new portal.sln file ([#1753](https://github.com/ssc-sp/datahub-portal/issues/1753)) ([640c551](https://github.com/ssc-sp/datahub-portal/commit/640c551c06529db22d22d1b0d47b14d34cc00f55))
* removed code for client secret post to enabled basic auth ([#1818](https://github.com/ssc-sp/datahub-portal/issues/1818)) ([4dba73f](https://github.com/ssc-sp/datahub-portal/commit/4dba73f04998ba52e0412209664a0c3209e95839))
* Retrieves T&Cs change date from blob storage instead of GitHub ([#1767](https://github.com/ssc-sp/datahub-portal/issues/1767)) ([901ec43](https://github.com/ssc-sp/datahub-portal/commit/901ec436ccbb74658b3b023a4b4fb6e3fa41e6f1))
* Setting ViewedUser in UserCard to ensure they appear properly ([#1807](https://github.com/ssc-sp/datahub-portal/issues/1807)) ([1d3303b](https://github.com/ssc-sp/datahub-portal/commit/1d3303be3d6793ae7cb56f4d15b022f6ddd2b59b))
* Small text edits ([#1775](https://github.com/ssc-sp/datahub-portal/issues/1775)) ([28a257e](https://github.com/ssc-sp/datahub-portal/commit/28a257e9cf3d4b3c6bcf4d1863a78db0309ea41e))
* specflow tests fail in pipelines ([#1789](https://github.com/ssc-sp/datahub-portal/issues/1789)) ([4f39421](https://github.com/ssc-sp/datahub-portal/commit/4f394213ec44fdc322a4c2c2c98f909a079ef7ed))
* Specflow tests updated to avoid concurrency issues ([#1770](https://github.com/ssc-sp/datahub-portal/issues/1770)) ([2e7eb2f](https://github.com/ssc-sp/datahub-portal/commit/2e7eb2f3878f39fc17418db8be9ce2ef76d54c9b))
* tentative fix for invalid jwt with GCCF ([#1811](https://github.com/ssc-sp/datahub-portal/issues/1811)) ([ffef69d](https://github.com/ssc-sp/datahub-portal/commit/ffef69dabad800577355066992b41ac727f1c5f8))
* Terrafom output handler fails on pre-resource run ([#1800](https://github.com/ssc-sp/datahub-portal/issues/1800)) ([981059a](https://github.com/ssc-sp/datahub-portal/commit/981059a5902a298b3fdb83f7eac86f158739ef7a))
* Updating security topbar so it sticks to the top ([#1804](https://github.com/ssc-sp/datahub-portal/issues/1804)) ([ad7f6d2](https://github.com/ssc-sp/datahub-portal/commit/ad7f6d2fbf8d126ce4f527cfd3d463315c915c33))
* Updating title on the web app share page for a11y ([#1758](https://github.com/ssc-sp/datahub-portal/issues/1758)) ([7bcfc65](https://github.com/ssc-sp/datahub-portal/commit/7bcfc65c76305fea0587d1beed994cf31a4a2137))


### Performance Improvements

* Added improved logging to function runs ([#1776](https://github.com/ssc-sp/datahub-portal/issues/1776)) ([b5f6370](https://github.com/ssc-sp/datahub-portal/commit/b5f63704db5cfd0b50a576881058fa6486c01dbc))

## [7.0.3](https://github.com/ssc-sp/datahub-portal/compare/v7.0.2...v7.0.3) (2025-09-18)


### Bug Fixes

* test case fixes for pong service ([#1742](https://github.com/ssc-sp/datahub-portal/issues/1742)) ([f1cd7bb](https://github.com/ssc-sp/datahub-portal/commit/f1cd7bb4623f006dacd6b7c728482c43c53c3f27))

## [7.0.2](https://github.com/ssc-sp/datahub-portal/compare/v7.0.1...v7.0.2) (2025-09-17)


### Bug Fixes

* Removing delay for displaying search results ([#1738](https://github.com/ssc-sp/datahub-portal/issues/1738)) ([fc0bd1d](https://github.com/ssc-sp/datahub-portal/commit/fc0bd1d7620024f29f96841d87380611b3938e2f))
* Restored statistics download ([#1739](https://github.com/ssc-sp/datahub-portal/issues/1739)) ([f96118a](https://github.com/ssc-sp/datahub-portal/commit/f96118af4c282f7d1a4c2248e218e3a5a0d6b5df))

## [7.0.1](https://github.com/ssc-sp/datahub-portal/compare/v7.0.0...v7.0.1) (2025-09-12)


### Bug Fixes

* terraform output handler fix ([#1735](https://github.com/ssc-sp/datahub-portal/issues/1735)) ([2e977db](https://github.com/ssc-sp/datahub-portal/commit/2e977db0fedd7a539e13f08ea3f1abc29ed80971))

## [7.0.0](https://github.com/ssc-sp/datahub-portal/compare/v6.1.0...v7.0.0) (2025-09-10)


### ⚠ BREAKING CHANGES

* Switching to use GC Notify for email notifications ([#1707](https://github.com/ssc-sp/datahub-portal/issues/1707))
* accessibility and nuget package updates ([#1705](https://github.com/ssc-sp/datahub-portal/issues/1705))
* upgrade solution to dotnet 9 ([#1634](https://github.com/ssc-sp/datahub-portal/issues/1634))

### Features

* Added seasonal backgrounds for the BarebonesPublicLayout ([#1726](https://github.com/ssc-sp/datahub-portal/issues/1726)) ([02e5f74](https://github.com/ssc-sp/datahub-portal/commit/02e5f74491b124be144e329dc180bf96fc56d6c6))
* Additional cluster configuration for Databricks ([#1710](https://github.com/ssc-sp/datahub-portal/issues/1710)) ([1e886b3](https://github.com/ssc-sp/datahub-portal/commit/1e886b3877945b7be1bdf821ec54650a26298f4c))
* Changing the workspace metadata page to display the info received from Hosting Services ([#1679](https://github.com/ssc-sp/datahub-portal/issues/1679)) ([f884dd6](https://github.com/ssc-sp/datahub-portal/commit/f884dd6b0fdcc11440ccb5a624f9938a977e217a))
* Correlation ID ([#1700](https://github.com/ssc-sp/datahub-portal/issues/1700)) ([3f3a2dd](https://github.com/ssc-sp/datahub-portal/commit/3f3a2dd53be7681b1558d3f79ef994ce58effb62))
* Dark Theme ([#1708](https://github.com/ssc-sp/datahub-portal/issues/1708)) ([9932152](https://github.com/ssc-sp/datahub-portal/commit/9932152a47fe9a6376779dee5eb8fadb7c77bfa2))
* Delete button for Announcement ([#1701](https://github.com/ssc-sp/datahub-portal/issues/1701)) ([37e6a5e](https://github.com/ssc-sp/datahub-portal/commit/37e6a5ed3eb3f8cd088990482980150f396c4f99))
* Dotnet function improvements ([#1732](https://github.com/ssc-sp/datahub-portal/issues/1732)) ([af4c2d3](https://github.com/ssc-sp/datahub-portal/commit/af4c2d378b6d21a8b4d000ff5c7121d8ca18920b))
* file storage search ([#1635](https://github.com/ssc-sp/datahub-portal/issues/1635)) ([77dd27b](https://github.com/ssc-sp/datahub-portal/commit/77dd27b6003e9e20480c98d89d16502f1009e02f))
* Redesigned the login page for the platform ([#1703](https://github.com/ssc-sp/datahub-portal/issues/1703)) ([016092d](https://github.com/ssc-sp/datahub-portal/commit/016092d3ba7b94974252c1a8ce4801644f12c4ec))
* Split localization into multiple files ([#1718](https://github.com/ssc-sp/datahub-portal/issues/1718)) ([ee75125](https://github.com/ssc-sp/datahub-portal/commit/ee75125de6ffe473ccc943d79e3de1208d5b8332))
* Switching to use GC Notify for email notifications ([#1707](https://github.com/ssc-sp/datahub-portal/issues/1707)) ([fca87d9](https://github.com/ssc-sp/datahub-portal/commit/fca87d9dcf6ec854a3a5df89e291447ad913d142))
* track user role changes ([#1669](https://github.com/ssc-sp/datahub-portal/issues/1669)) ([48addc1](https://github.com/ssc-sp/datahub-portal/commit/48addc1e8c22c3c6bbaef5057bf65533fca078af))
* Workspace Versioning Functionality ([#1683](https://github.com/ssc-sp/datahub-portal/issues/1683)) ([65b580c](https://github.com/ssc-sp/datahub-portal/commit/65b580c5fb2f14eae759995d255701d1be860cbb))


### Bug Fixes

* Adding a missing comma in the French localization json ([#1702](https://github.com/ssc-sp/datahub-portal/issues/1702)) ([ba4dda0](https://github.com/ssc-sp/datahub-portal/commit/ba4dda0e50090b6ab6cbdb53fdab2d88f2454378))
* Bug [#11757](https://github.com/ssc-sp/datahub-portal/issues/11757) - downloading data from tables doesn't work when deployed in Azure ([#1723](https://github.com/ssc-sp/datahub-portal/issues/1723)) ([8631d50](https://github.com/ssc-sp/datahub-portal/commit/8631d50758d284a4ed798817e4f8491fdd1b545e))
* Changed the text about publishing to Open Government on the workspace dashboard ([#1709](https://github.com/ssc-sp/datahub-portal/issues/1709)) ([991b496](https://github.com/ssc-sp/datahub-portal/commit/991b496d79c86c59d5cde59fb4397e82dcee22c5))
* Fixed an issue where the acronym and usage percent variables were swapped ([#1734](https://github.com/ssc-sp/datahub-portal/issues/1734)) ([35b51f4](https://github.com/ssc-sp/datahub-portal/commit/35b51f493b7b2ca11c8fc7fe45f9a56d8dda90f5))
* prevent dark background flicker ([#1725](https://github.com/ssc-sp/datahub-portal/issues/1725)) ([2f27ba6](https://github.com/ssc-sp/datahub-portal/commit/2f27ba6c714c42e6a2c0e6018a71cd2b380bac61))
* reorg try/catch to avoid disconnected exception ([#1714](https://github.com/ssc-sp/datahub-portal/issues/1714)) ([3bfb7b2](https://github.com/ssc-sp/datahub-portal/commit/3bfb7b234aeeb648571a650a82d47bb5f5fda700))
* workspace card does not show provisioned tools ([#1704](https://github.com/ssc-sp/datahub-portal/issues/1704)) ([70dd26e](https://github.com/ssc-sp/datahub-portal/commit/70dd26e5475f954742efb9da653114d5ad2aae77))


### Miscellaneous Chores

* accessibility and nuget package updates ([#1705](https://github.com/ssc-sp/datahub-portal/issues/1705)) ([ed17cc0](https://github.com/ssc-sp/datahub-portal/commit/ed17cc0ee27aea598392c845f11bdc96ae96d657))
* upgrade solution to dotnet 9 ([#1634](https://github.com/ssc-sp/datahub-portal/issues/1634)) ([a801f95](https://github.com/ssc-sp/datahub-portal/commit/a801f95e9c7f383b83527462e4bda4db8f44e700))

## [6.1.0](https://github.com/ssc-sp/datahub-portal/compare/v6.0.4...v6.1.0) (2025-07-14)


### Features

* Added a new button to make it easier for the FSDH team to feature projects on the Explore page ([#1687](https://github.com/ssc-sp/datahub-portal/issues/1687)) ([2b1c752](https://github.com/ssc-sp/datahub-portal/commit/2b1c75218ef7822ea8430642960f005401df7489))
* better UX after healthcheck run is triggered ([#1694](https://github.com/ssc-sp/datahub-portal/issues/1694)) ([62a3a06](https://github.com/ssc-sp/datahub-portal/commit/62a3a06643b032943fd27e4b33f2768ed2478e2a))


### Bug Fixes

* Disabling self registration in the proof-of-concept environment and updating public landing page ([#1697](https://github.com/ssc-sp/datahub-portal/issues/1697)) ([8762bfb](https://github.com/ssc-sp/datahub-portal/commit/8762bfb35785e278b05ff71fcf8d1bf50b08f174))

## [6.0.4](https://github.com/ssc-sp/datahub-portal/compare/v6.0.3...v6.0.4) (2025-07-09)


### Bug Fixes

* fix for updated db names ([#1695](https://github.com/ssc-sp/datahub-portal/issues/1695)) ([e29366e](https://github.com/ssc-sp/datahub-portal/commit/e29366e55f9ac4e78a9a1c199374037520f71c52))
* storage report bug when no usage data is available ([#1688](https://github.com/ssc-sp/datahub-portal/issues/1688)) ([94aad9d](https://github.com/ssc-sp/datahub-portal/commit/94aad9da2169b9238f754037f8e96a8afc909c68))

## [6.0.3](https://github.com/ssc-sp/datahub-portal/compare/v6.0.2...v6.0.3) (2025-07-08)


### Bug Fixes

* Fixing placement of announcement header on home page ([#1691](https://github.com/ssc-sp/datahub-portal/issues/1691)) ([816154c](https://github.com/ssc-sp/datahub-portal/commit/816154ca51ec5cb24cf34cd96313a0e11452ad69))

## [6.0.2](https://github.com/ssc-sp/datahub-portal/compare/v6.0.1...v6.0.2) (2025-07-07)


### Reverts

* Revert "fix: Improve announcement card on Home page to include button in article markup" ([#1689](https://github.com/ssc-sp/datahub-portal/issues/1689)) ([46a1ce8](https://github.com/ssc-sp/datahub-portal/commit/46a1ce8b4e9c7d5019620808bb9c97fea5ebc43c))

## [6.0.1](https://github.com/ssc-sp/datahub-portal/compare/v6.0.0...v6.0.1) (2025-07-07)


### Bug Fixes

* Improve announcement card on Home page to include button in article markup ([#1684](https://github.com/ssc-sp/datahub-portal/issues/1684)) ([b626945](https://github.com/ssc-sp/datahub-portal/commit/b62694546f54dcde9246ba024b7cb3f1d499cdb4))
* local time for healthcheck ([#1682](https://github.com/ssc-sp/datahub-portal/issues/1682)) ([882fcfd](https://github.com/ssc-sp/datahub-portal/commit/882fcfdc4d9e7f07ca4445dcd51b4b9633291d5d))
* Minor try/catch for better error message on costing refresh in production ([#1685](https://github.com/ssc-sp/datahub-portal/issues/1685)) ([7c408d6](https://github.com/ssc-sp/datahub-portal/commit/7c408d67e17dd9ff27eabc0db9edbac4edb0248a))

## [6.0.0](https://github.com/ssc-sp/datahub-portal/compare/v5.0.0...v6.0.0) (2025-06-24)


### ⚠ BREAKING CHANGES

* Database cleanup and documentation ([#1672](https://github.com/ssc-sp/datahub-portal/issues/1672))
* Migration fix and updated database schema and doc ([#1667](https://github.com/ssc-sp/datahub-portal/issues/1667))
* Spring cleanup ([#1664](https://github.com/ssc-sp/datahub-portal/issues/1664))

### Features

* Added 'access from databricks' link to workspace storage ([#1671](https://github.com/ssc-sp/datahub-portal/issues/1671)) ([2b7554b](https://github.com/ssc-sp/datahub-portal/commit/2b7554bdf421c359d32b4d77ccc2ceb5234384cf))
* Automating version updates for build (green light) changes ([#1670](https://github.com/ssc-sp/datahub-portal/issues/1670)) ([e5e7bcd](https://github.com/ssc-sp/datahub-portal/commit/e5e7bcdef570a6493314e84fcacfcf03d63093b9))
* CBR Budget Report ([#1668](https://github.com/ssc-sp/datahub-portal/issues/1668)) ([e1a8c73](https://github.com/ssc-sp/datahub-portal/commit/e1a8c73b484eec2798c076a1a14907d9b637d286))
* disable inactive users ([#1659](https://github.com/ssc-sp/datahub-portal/issues/1659)) ([4c22868](https://github.com/ssc-sp/datahub-portal/commit/4c22868a6ec9259b559f3832998084479e2fc658))
* In-portal statistics and reports ([#1638](https://github.com/ssc-sp/datahub-portal/issues/1638)) ([af049ce](https://github.com/ssc-sp/datahub-portal/commit/af049ce094382755d26287b2c73a92a8f2eb1328))
* updated code to handle group file delete operation ([#1666](https://github.com/ssc-sp/datahub-portal/issues/1666)) ([e6cb433](https://github.com/ssc-sp/datahub-portal/commit/e6cb43309db91b6042ff5917d10940ab80e71d9a))


### Bug Fixes

* Announcement section is now hidden on the home page when there's nothing to announce ([#1675](https://github.com/ssc-sp/datahub-portal/issues/1675)) ([a838407](https://github.com/ssc-sp/datahub-portal/commit/a8384071c8128c8fa4b0fe7447c45bd88b6e965c))
* Deleted workspaces and removed users no longer appear on the Explore page ([#1676](https://github.com/ssc-sp/datahub-portal/issues/1676)) ([bbe5be3](https://github.com/ssc-sp/datahub-portal/commit/bbe5be3ddfb874dc3eef457357365ad8ce16246a))
* Fix notification records not being saved, and logging ([#1654](https://github.com/ssc-sp/datahub-portal/issues/1654)) ([0529848](https://github.com/ssc-sp/datahub-portal/commit/0529848ca7f39007d4ae4be709b2b1ea98643352))
* Fixed an issue with the metadata editor ([#1674](https://github.com/ssc-sp/datahub-portal/issues/1674)) ([79b46a7](https://github.com/ssc-sp/datahub-portal/commit/79b46a74c32b29f2b6162d64dc8e7f506058c017))
* Migration fix and updated database schema and doc ([#1667](https://github.com/ssc-sp/datahub-portal/issues/1667)) ([96eaf30](https://github.com/ssc-sp/datahub-portal/commit/96eaf30c90912a5048a63f65e7abdf582868ca34))
* Minor fixes for non logged users ([#1663](https://github.com/ssc-sp/datahub-portal/issues/1663)) ([960d701](https://github.com/ssc-sp/datahub-portal/commit/960d701d24cb75f422a5cb0cd5235ea848f436d4))
* Removed the ability to set a user's role as disabled and removed the ability to set a new user as a removed user ([#1665](https://github.com/ssc-sp/datahub-portal/issues/1665)) ([e41594d](https://github.com/ssc-sp/datahub-portal/commit/e41594d3bf8e2a1d1d278e35ece00069e6e6ed0b))
* updated rules to allow only single workspace lead ([#1681](https://github.com/ssc-sp/datahub-portal/issues/1681)) ([2ae7e7c](https://github.com/ssc-sp/datahub-portal/commit/2ae7e7c5722fc4180aa66af7604b2f6b5fcc91b8))
* Updated the text on the register page to explain how to get started ([#1678](https://github.com/ssc-sp/datahub-portal/issues/1678)) ([a9a7d03](https://github.com/ssc-sp/datahub-portal/commit/a9a7d03ffab59cd3ace730e05af63665e53c133c))
* Website is missing a robots.txt file ([#1658](https://github.com/ssc-sp/datahub-portal/issues/1658)) ([84deccc](https://github.com/ssc-sp/datahub-portal/commit/84deccc56d7d856c34a7cecf5789dd70676ba62f))


### Miscellaneous Chores

* Database cleanup and documentation ([#1672](https://github.com/ssc-sp/datahub-portal/issues/1672)) ([4f36ab7](https://github.com/ssc-sp/datahub-portal/commit/4f36ab70fa3040ac694c4af55c55de6db5a23d4f))
* Spring cleanup ([#1664](https://github.com/ssc-sp/datahub-portal/issues/1664)) ([f0ca491](https://github.com/ssc-sp/datahub-portal/commit/f0ca49177f01b4f84477f53becfbbe44dbea6a3a))

## [5.0.0](https://github.com/ssc-sp/datahub-portal/compare/v4.0.10...v5.0.0) (2025-05-21)


### ⚠ BREAKING CHANGES

* Changed GC Hosting Controller output to dictionary to simplify oci integration ([#1648](https://github.com/ssc-sp/datahub-portal/issues/1648))
* Versioning and Redeployment of Deleted Resources ([#1633](https://github.com/ssc-sp/datahub-portal/issues/1633))

### Features

* Add to environment group at portal user creation ([#1639](https://github.com/ssc-sp/datahub-portal/issues/1639)) ([d4870ed](https://github.com/ssc-sp/datahub-portal/commit/d4870eda7c5a3ba30864a02cc934b912b7be690e))
* Add unit tests and validation to AddToGroupFunction ([#1643](https://github.com/ssc-sp/datahub-portal/issues/1643)) ([5edeb99](https://github.com/ssc-sp/datahub-portal/commit/5edeb99b124bda4a1a204f117ab131658a14bf23))
* CBR and workspace creation ([#1615](https://github.com/ssc-sp/datahub-portal/issues/1615)) ([e1c0388](https://github.com/ssc-sp/datahub-portal/commit/e1c038833990198f0a7d8842f93b894ccab7adf1))
* CBR Budget Management  ([#1640](https://github.com/ssc-sp/datahub-portal/issues/1640)) ([0ca640f](https://github.com/ssc-sp/datahub-portal/commit/0ca640ff150aa23b113167e1f109bcee2bf0aab6))
* Codifying the release migration develop to prod ([#1650](https://github.com/ssc-sp/datahub-portal/issues/1650)) ([ca67a4f](https://github.com/ssc-sp/datahub-portal/commit/ca67a4f886ddf004b78decd76e0463ef33fc9c2e))
* Convetional Commit Messages ([#1628](https://github.com/ssc-sp/datahub-portal/issues/1628)) ([5c8f7e7](https://github.com/ssc-sp/datahub-portal/commit/5c8f7e792d59184ca554876b690552a4edce9540))
* create page where admins can update/add versions ([#1655](https://github.com/ssc-sp/datahub-portal/issues/1655)) ([c3d877b](https://github.com/ssc-sp/datahub-portal/commit/c3d877bcab2376289ad0fd8445bebcc21a5a205f))
* new rule for workspaces lead limit and misc blazor improvements ([#1651](https://github.com/ssc-sp/datahub-portal/issues/1651)) ([012bb36](https://github.com/ssc-sp/datahub-portal/commit/012bb36358da2616bf3e8eb2f0caa5b557fcaaa2))
* replace Elemental with Mud components on metadata pages ([#1627](https://github.com/ssc-sp/datahub-portal/issues/1627)) ([6864179](https://github.com/ssc-sp/datahub-portal/commit/686417997d0e7e8a823eaeaa3e69b90287aa6a9c))
* select/de-select all files in File Explorer ([#1653](https://github.com/ssc-sp/datahub-portal/issues/1653)) ([b55f57b](https://github.com/ssc-sp/datahub-portal/commit/b55f57bf839d7daa7795e8940bd572fbb5d624cc))
* Versioning and Redeployment of Deleted Resources ([#1633](https://github.com/ssc-sp/datahub-portal/issues/1633)) ([f314282](https://github.com/ssc-sp/datahub-portal/commit/f3142825ad5abf15b33a001c00ab7c99b81d0a81))


### Bug Fixes

* added permission to create labels ([cb59872](https://github.com/ssc-sp/datahub-portal/commit/cb598726cae8772e569505a69e2e201b145f37f9))
* fixed usercard crashing when looking for missing json file ([#1647](https://github.com/ssc-sp/datahub-portal/issues/1647)) ([f79bfcf](https://github.com/ssc-sp/datahub-portal/commit/f79bfcf3906d72a83f58d8c056558cd26e75cc2f))
* Fixing issue where the "Added to Workspace" date is not reset after re-adding a user to the workspace ([#1631](https://github.com/ssc-sp/datahub-portal/issues/1631)) ([7c28823](https://github.com/ssc-sp/datahub-portal/commit/7c288230da716c6fbf626e09a05582e646fb5022))
* Resolving an exception on the home page when a user's language hasn't been selected yet ([#1652](https://github.com/ssc-sp/datahub-portal/issues/1652)) ([3430e9f](https://github.com/ssc-sp/datahub-portal/commit/3430e9f0becb373d2447ddc6c2a7bdbab381c9b7))
* resource provisioner failing ([#1656](https://github.com/ssc-sp/datahub-portal/issues/1656)) ([c2a63f9](https://github.com/ssc-sp/datahub-portal/commit/c2a63f9948ba2ad63a93b7932a670569279312eb))
* restore PR template ([352da74](https://github.com/ssc-sp/datahub-portal/commit/352da74e84871e9b02f9f21dcd88c76c31ccf7b6))
* robust handling of user time zones ([#1646](https://github.com/ssc-sp/datahub-portal/issues/1646)) ([bc45404](https://github.com/ssc-sp/datahub-portal/commit/bc45404c467e6da8372495a59eafd1f98996d6ba))
* terraform output handler ([#1657](https://github.com/ssc-sp/datahub-portal/issues/1657)) ([e5b060b](https://github.com/ssc-sp/datahub-portal/commit/e5b060be2dc0ce57584e391e123e73622d729c19))


### Code Refactoring

* Changed GC Hosting Controller output to dictionary to simplify oci integration ([#1648](https://github.com/ssc-sp/datahub-portal/issues/1648)) ([baa6334](https://github.com/ssc-sp/datahub-portal/commit/baa63347a6122520669848f03b65d74f167bce0e))



<!-- prettier-ignore-end -->
